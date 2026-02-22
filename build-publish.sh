#!/usr/bin/env bash
#
# build-publish.sh
#
# Builds and publishes all 37 QuVian SharedLibrary NuGet packages to nuget.org.
# Packages are processed in strict dependency order so that:
#   - During the build phase, each package can resolve its QuVian dependencies
#     from the local feed (populated by earlier packs in the same run).
#   - During the push phase, dependencies are live on nuget.org before any
#     package that depends on them is published.
#
# USAGE
#   ./build-publish.sh [OPTIONS]
#
# OPTIONS
#   --dry-run     Build (pack) all packages but do not push to nuget.org
#   --skip-push   Same as --dry-run
#   --clean       Delete the local feed directory before starting (forces full rebuild)
#   --help        Show this help and exit
#
# REQUIREMENTS
#   - HEAD must be tagged with a semver version:  git tag v2.0.0
#   - NUGET_API_KEY environment variable must contain a valid nuget.org API key
#     (not required when using --dry-run or --skip-push)
#   - dotnet SDK 9 or later must be in PATH
#
# HOW VERSIONING WORKS
#   The version is read exclusively from the git tag on HEAD.
#   No .csproj file is modified on disk.  The /p:Version override is passed
#   to dotnet pack at build time, so the produced .nupkg carries the git tag
#   version while the repository files remain unchanged.
#
# RE-RUNNING AFTER PARTIAL FAILURE
#   The push phase uses --skip-duplicate, so packages that were already
#   successfully pushed are skipped safely.  Simply re-run the script.
#   Use --clean only if you also want to rebuild from scratch.

set -euo pipefail

# ---------------------------------------------------------------------------
# Configuration
# ---------------------------------------------------------------------------

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
LOCAL_FEED="$SCRIPT_DIR/.nuget-local-feed"
NUGET_SOURCE="https://api.nuget.org/v3/index.json"

SKIP_PUSH=false
CLEAN_FEED=false

# ---------------------------------------------------------------------------
# Argument parsing
# ---------------------------------------------------------------------------

for arg in "$@"; do
  case "$arg" in
    --dry-run|--skip-push) SKIP_PUSH=true ;;
    --clean)               CLEAN_FEED=true ;;
    --help|-h)
      sed -n '/^# USAGE/,/^[^#]/{ /^[^#]/d; p }' "$0" | sed 's/^# \?//'
      exit 0
      ;;
    *)
      echo "ERROR: Unknown option: $arg"
      echo "       Run with --help for usage."
      exit 1
      ;;
  esac
done

# ---------------------------------------------------------------------------
# Resolve version from git tag on HEAD
# ---------------------------------------------------------------------------

echo ""
echo "Resolving version from git tag..."

RAW_TAG=$(
  git -C "$SCRIPT_DIR" tag --points-at HEAD 2>/dev/null \
    | grep -E '^v?[0-9]+\.[0-9]+\.[0-9]+$' \
    | sort -V \
    | tail -1 \
  || true
)

if [[ -z "$RAW_TAG" ]]; then
  echo ""
  echo "ERROR: No semver tag found on HEAD."
  echo "       Create a tag first, for example:"
  echo "         git tag v2.0.0"
  echo "       Then re-run this script."
  exit 1
fi

# Strip optional leading 'v'
VERSION="${RAW_TAG#v}"
echo "  Version : $VERSION"
echo "  Git tag : $RAW_TAG"

# ---------------------------------------------------------------------------
# Prerequisites
# ---------------------------------------------------------------------------

if ! command -v dotnet &>/dev/null; then
  echo ""
  echo "ERROR: 'dotnet' not found in PATH. Install .NET SDK 9 or later."
  exit 1
fi

DOTNET_VERSION=$(dotnet --version 2>/dev/null || echo "unknown")
echo "  dotnet  : $DOTNET_VERSION"

if [[ "$SKIP_PUSH" == "false" ]] && [[ -z "${NUGET_API_KEY:-}" ]]; then
  echo ""
  echo "ERROR: NUGET_API_KEY environment variable is not set."
  echo "       Set it before running:"
  echo "         export NUGET_API_KEY=oy2..."
  echo "       Or run in dry-run mode to build without pushing:"
  echo "         ./build-publish.sh --dry-run"
  exit 1
fi

# Warn about uncommitted changes (they are included in the build as-is)
if ! git -C "$SCRIPT_DIR" diff --quiet 2>/dev/null \
|| ! git -C "$SCRIPT_DIR" diff --cached --quiet 2>/dev/null; then
  echo ""
  echo "WARNING: The working tree has uncommitted changes."
  echo "         The build will use the files on disk as-is."
fi

# ---------------------------------------------------------------------------
# Local feed setup
# ---------------------------------------------------------------------------

if [[ "$CLEAN_FEED" == "true" ]]; then
  echo ""
  echo "Cleaning local feed at: $LOCAL_FEED"
  rm -rf "$LOCAL_FEED"
fi

mkdir -p "$LOCAL_FEED"
echo "  Local feed : $LOCAL_FEED"

# ---------------------------------------------------------------------------
# Package list in strict dependency order
#
# Format of each entry:  "relative/path/to/Project.csproj|QuVian.PackageId"
#
# A package MUST appear after every package it directly or transitively
# depends on.  The dependency level is shown as a comment.
#
# Dependency map (QuVian dependencies only):
#
#   L0  AssemblyMarkers             (none)
#   L0  DataClassifications         (none)
#   L0  EndpointFilters.ExecutionTimes         (none)
#   L0  EndpointFilters.TraceIdentifierFilters (none)
#   L0  Endpoints.Hateoas           (none)
#   L0  Endpoints.Interfaces        (none)
#   L0  Extensions.ArrayExtensions  (none)
#   L0  Extensions.ClaimsPrincipalExtensions   (none)
#   L0  Extensions.HttpContextAccessorExtensions (none)
#   L0  Extensions.MemoryStreams.Cryptography   (none)
#   L0  Extensions.StringExtensions (none)
#   L0  Extensions.Strings.ComputeHashs        (none)
#   L0  Extensions.Swagger          (none)
#   L0  Extensions.TypeExtensions   (none)
#   L0  Filters.Essentials          (none)
#   L0  Helpers.Cryptography.Passwords         (none)
#   L0  Interfaces.Mappers          (none)
#   L0  MessageQueues.Interfaces    (none)
#   L0  Permissions                 (none)
#   L0  Pipelines.Validations       (none)
#   L0  Validations                 (none)
#
#   L1  Basics.SuccessOrFailures    -> TypeExtensions, Interfaces.Mappers
#   L1  Extensions.Strings.Cryptography  -> Helpers.Cryptography.Passwords
#   L1  Repositories.Interfaces     -> Filters.Essentials
#
#   L2  Basics.LogInterceptors      -> Basics.SuccessOrFailures
#   L2  Repositories.Specifications -> Repositories.Interfaces, Filters.Essentials
#
#   L3  Helpers.MockProviders       -> Basics.LogInterceptors
#   L3  MultiTenancy.Domain         -> Repositories.Interfaces
#   L3  Repositories.EntityFramework -> Repositories.Interfaces, Repositories.Specifications
#
#   L4  Basics.Dispatchers          -> AssemblyMarkers, SuccessOrFailures,
#                                       Helpers.MockProviders, MessageQueues.Interfaces,
#                                       Validations, Repositories.Interfaces
#   L4  Endpoints.Attributes.Deprecations -> Endpoints.Interfaces
#   L4  Interfaces                  -> MessageQueues.Interfaces, Repositories.Interfaces,
#                                       Repositories.Specifications, Validations
#   L4  MultiTenancy                -> ClaimsPrincipalExtensions, Strings.Cryptography,
#                                       MultiTenancy.Domain, Repositories.Interfaces,
#                                       Repositories.Specifications
#
#   L5  Dispatchers.Pipelines.AuditLogs -> Basics.Dispatchers, Helpers.MockProviders,
#                                           ClaimsPrincipalExtensions, Repositories.Specifications,
#                                           Repositories.Interfaces, StringExtensions,
#                                           Strings.Cryptography
#   L5  Dispatchers.Pipelines.OutboxingCommandResults -> Strings.Cryptography,
#                                                         MultiTenancy.Domain,
#                                                         Repositories.Interfaces,
#                                                         Repositories.Specifications,
#                                                         MessageQueues.Interfaces,
#                                                         Basics.Dispatchers
#   L5  Dispatchers.Pipelines.Transactions -> Basics.Dispatchers
#
#   L6  Endpoints.Essentials        -> Filters.Essentials, Endpoints.Interfaces,
#                                       Validations, StringExtensions,
#                                       Permissions, Basics.Dispatchers
# ---------------------------------------------------------------------------

PACKAGES=(

  # ---- Level 0: no QuVian dependencies ----------------------------------------

  "SharedLibrary.Basics.AssemblyMarkers/QuVian.SharedLibrary.Basics.AssemblyMarkers.csproj\
|QuVian.SharedLibrary.Basics.AssemblyMarkers"

  "SharedLibrary.Basics.DataClassifications/QuVian.SharedLibrary.Basics.DataClassifications.csproj\
|QuVian.SharedLibrary.Basics.DataClassifications"

  "SharedLibrary.EndpointFilters.ExecutionTimes/QuVian.SharedLibrary.EndpointFilters.ExecutionTimes.csproj\
|QuVian.SharedLibrary.EndpointFilters.ExecutionTimes"

  "SharedLibrary.EndpointFilters.TraceIdentifierFilters/QuVian.SharedLibrary.EndpointFilters.TraceIdentifierFilters.csproj\
|QuVian.SharedLibrary.EndpointFilters.TraceIdentifierFilters"

  "SharedLibrary.Endpoints.Hateoas/QuVian.SharedLibrary.Endpoints.Hateoas.csproj\
|QuVian.SharedLibrary.Endpoints.Hateoas"

  "SharedLibrary.Endpoints.Interfaces/QuVian.SharedLibrary.Endpoints.Interfaces.csproj\
|QuVian.SharedLibrary.Endpoints.Interfaces"

  "SharedLibrary.Extensions.ArrayExtensions/SharedLibrary.Extensions.ArrayExtensions/QuVian.SharedLibrary.Extensions.ArrayExtensions.csproj\
|QuVian.SharedLibrary.Extensions.ArrayExtensions"

  "SharedLibrary.Extensions.ClaimsPrincipalExtensions/QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions/QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions.csproj\
|QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions"

  "SharedLibrary.Extensions.HttpContextAccessorExtensions/SharedLibrary.Extensions.HttpContextAccessorExtensions/QuVian.SharedLibrary.Extensions.HttpContextAccessorExtensions.csproj\
|QuVian.SharedLibrary.Extensions.HttpContextAccessorExtensions"

  "SharedLibrary.Extensions.MemoryStreams.Cryptography/QuVian.SharedLibrary.Extensions.MemoryStreams.Cryptography.csproj\
|QuVian.SharedLibrary.Extensions.MemoryStreams.Cryptography"

  "SharedLibrary.Extensions.StringExtensions/QuVian.SharedLibrary.Extensions.StringExtensions/QuVian.SharedLibrary.Extensions.StringExtensions.csproj\
|QuVian.SharedLibrary.Extensions.StringExtensions"

  "SharedLibrary.Extensions.Strings.ComputeHashs/QuVian.SharedLibrary.Extensions.Strings.ComputeHashs.csproj\
|QuVian.SharedLibrary.Extensions.Strings.ComputeHashs"

  "SharedLibrary.Extensions.Swagger/QuVian.SharedLibrary.Extensions.Swagger.csproj\
|QuVian.SharedLibrary.Extensions.Swagger"

  "SharedLibrary.Extensions.TypeExtensions/SharedLibrary.Extensions.TypeExtensions/QuVian.SharedLibrary.Extensions.TypeExtensions.csproj\
|QuVian.SharedLibrary.Extensions.TypeExtensions"

  "SharedLibrary.Filters.Essentials/QuVian.SharedLibrary.Filters.Essentials.csproj\
|QuVian.SharedLibrary.Filters.Essentials"

  "SharedLibrary.Helpers.Cryptography.Passwords/QuVian.SharedLibrary.Helpers.Cryptography.Passwords.csproj\
|QuVian.SharedLibrary.Helpers.Cryptography.Passwords"

  "SharedLibrary.Interfaces.Mappers/QuVian.SharedLibrary.Interfaces.Mappers.csproj\
|QuVian.SharedLibrary.Interfaces.Mappers"

  "SharedLibrary.MessageQueues.Interfaces/QuVian.SharedLibrary.MessageQueues.Interfaces.csproj\
|QuVian.SharedLibrary.MessageQueues.Interfaces"

  "SharedLibrary.Permissions/QuVian.SharedLibrary.Permissions.csproj\
|QuVian.SharedLibrary.Permissions"

  "SharedLibrary.Pipelines.Validations/QuVian.SharedLibrary.Pipelines.Validations.csproj\
|QuVian.SharedLibrary.Pipelines.Validations"

  "SharedLibrary.Validations/QuVian.SharedLibrary.Validations.csproj\
|QuVian.SharedLibrary.Validations"

  # ---- Level 1: depend only on Level 0 ----------------------------------------

  # -> TypeExtensions, Interfaces.Mappers
  "SharedLibrary.Basics.SuccessOrFailures/QuVian.SharedLibrary.Basics.SuccessOrFailures.csproj\
|QuVian.SharedLibrary.Basics.SuccessOrFailures"

  # -> Helpers.Cryptography.Passwords
  "SharedLibrary.Extensions.Strings.Cryptography/QuVian.SharedLibrary.Extensions.Strings.Cryptography.csproj\
|QuVian.SharedLibrary.Extensions.Strings.Cryptography"

  # -> Filters.Essentials
  "SharedLibrary.Repositories.Interfaces/QuVian.SharedLibrary.Repositories.Interfaces.csproj\
|QuVian.SharedLibrary.Repositories.Interfaces"

  # ---- Level 2: depend on Level 0+1 -------------------------------------------

  # -> Basics.SuccessOrFailures
  "SharedLibrary.Basics.LogInterceptors/QuVian.SharedLibrary.Basics.LogInterceptors.csproj\
|QuVian.SharedLibrary.Basics.LogInterceptors"

  # -> Repositories.Interfaces, Filters.Essentials
  "SharedLibrary.Repositories.Specifications/QuVian.SharedLibrary.Repositories.Specifications.csproj\
|QuVian.SharedLibrary.Repositories.Specifications"

  # ---- Level 3: depend on Level 0+1+2 -----------------------------------------

  # -> Basics.LogInterceptors
  "SharedLibrary.Helpers.MockProviders/QuVian.SharedLibrary.Helpers.MockProviders.csproj\
|QuVian.SharedLibrary.Helpers.MockProviders"

  # -> Repositories.Interfaces
  "SharedLibrary.MultiTenancy.Domain/QuVian.SharedLibrary.MultiTenancy.Domain.csproj\
|QuVian.SharedLibrary.MultiTenancy.Domain"

  # -> Repositories.Interfaces, Repositories.Specifications
  "SharedLibrary.Repositories.EntityFramework/QuVian.SharedLibrary.Repositories.EntityFramework.csproj\
|QuVian.SharedLibrary.Repositories.EntityFramework"

  # ---- Level 4: depend on Level 0+1+2+3 ---------------------------------------

  # -> AssemblyMarkers, SuccessOrFailures, Helpers.MockProviders,
  #    MessageQueues.Interfaces, Validations, Repositories.Interfaces
  "SharedLibrary.Basics.Dispatchers/QuVian.SharedLibrary.Basics.Dispatchers.csproj\
|QuVian.SharedLibrary.Basics.Dispatchers"

  # -> Endpoints.Interfaces
  "SharedLibrary.Endpoints.Attributes.Deprecations/QuVian.SharedLibrary.Endpoints.Attributes.Deprecations.csproj\
|QuVian.SharedLibrary.Endpoints.Attributes.Deprecations"

  # -> MessageQueues.Interfaces, Repositories.Interfaces,
  #    Repositories.Specifications, Validations
  "SharedLibrary.Interfaces/QuVian.SharedLibrary.Interfaces.csproj\
|QuVian.SharedLibrary.Interfaces"

  # -> ClaimsPrincipalExtensions, Strings.Cryptography,
  #    MultiTenancy.Domain, Repositories.Interfaces, Repositories.Specifications
  "SharedLibrary.MultiTenancy/QuVian.SharedLibrary.MultiTenancy.csproj\
|QuVian.SharedLibrary.MultiTenancy"

  # ---- Level 5: depend on Level 0+1+2+3+4 -------------------------------------

  # -> Basics.Dispatchers, Helpers.MockProviders, ClaimsPrincipalExtensions,
  #    Repositories.Specifications, Repositories.Interfaces,
  #    StringExtensions, Strings.Cryptography
  "SharedLibrary.Dispatchers.Pipelines.AuditLogs/QuVian.SharedLibrary.Dispatchers.Pipelines.AuditLogs.csproj\
|QuVian.SharedLibrary.Dispatchers.Pipelines.AuditLogs"

  # -> Strings.Cryptography, MultiTenancy.Domain, Repositories.Interfaces,
  #    Repositories.Specifications, MessageQueues.Interfaces, Basics.Dispatchers
  "SharedLibrary.Dispatchers.Pipelines.OutboxingCommandResults/QuVian.SharedLibrary.Dispatchers.Pipelines.OutboxingCommandResults.csproj\
|QuVian.SharedLibrary.Dispatchers.Pipelines.OutboxingCommandResults"

  # -> Basics.Dispatchers
  "SharedLibrary.Pipelines.Transactions/QuVian.SharedLibrary.Dispatchers.Pipelines.Transactions.csproj\
|QuVian.SharedLibrary.Dispatchers.Pipelines.Transactions"

  # ---- Level 6: depend on Level 0+1+2+3+4+5 -----------------------------------

  # -> Filters.Essentials, Endpoints.Interfaces, Validations,
  #    StringExtensions, Permissions, Basics.Dispatchers
  "SharedLibrary.Endpoints.Essentials/QuVian.SharedLibrary.Endpoints.Essentials.csproj\
|QuVian.SharedLibrary.Endpoints.Essentials"

)

TOTAL=${#PACKAGES[@]}

# ---------------------------------------------------------------------------
# BUILD PHASE - pack all packages to the local feed in dependency order
# ---------------------------------------------------------------------------

echo ""
echo "================================================================"
echo " BUILD PHASE  ($TOTAL packages)"
echo "================================================================"

FAILED_BUILDS=()
COUNT=0

for ENTRY in "${PACKAGES[@]}"; do
  IFS='|' read -r REL_PATH PKG_ID <<< "$ENTRY"
  FULL_PATH="$SCRIPT_DIR/$REL_PATH"
  COUNT=$((COUNT + 1))

  printf "\n[%02d/%02d] %s\n" "$COUNT" "$TOTAL" "$PKG_ID"

  if ! [[ -f "$FULL_PATH" ]]; then
    echo "  -> MISSING csproj: $FULL_PATH"
    FAILED_BUILDS+=("$PKG_ID (csproj not found)")
    continue
  fi

  if dotnet pack "$FULL_PATH" \
      --configuration Release \
      /p:Version="$VERSION" \
      /p:GeneratePackageOnBuild=false \
      --output "$LOCAL_FEED" \
      --verbosity minimal; then
    echo "  -> OK"
  else
    echo "  -> FAILED"
    FAILED_BUILDS+=("$PKG_ID")
  fi
done

echo ""
if [[ ${#FAILED_BUILDS[@]} -gt 0 ]]; then
  echo "================================================================"
  echo " BUILD FAILED ($((TOTAL - ${#FAILED_BUILDS[@]}))/$TOTAL succeeded)"
  echo " Failed packages:"
  printf '   - %s\n' "${FAILED_BUILDS[@]}"
  echo "================================================================"
  exit 1
fi

NUPKG_COUNT=$(find "$LOCAL_FEED" -maxdepth 1 -name "*.nupkg" | wc -l | tr -d ' ')
echo "================================================================"
echo " BUILD COMPLETE - $NUPKG_COUNT .nupkg files ready in local feed"
echo "================================================================"

# ---------------------------------------------------------------------------
# PUSH PHASE - publish all packages to nuget.org in dependency order
# ---------------------------------------------------------------------------

if [[ "$SKIP_PUSH" == "true" ]]; then
  echo ""
  echo "Push skipped (--dry-run / --skip-push)."
  echo "Packages are ready in: $LOCAL_FEED"
  exit 0
fi

echo ""
echo "================================================================"
echo " PUSH PHASE  ($TOTAL packages -> nuget.org)"
echo "================================================================"

FAILED_PUSHES=()
COUNT=0

for ENTRY in "${PACKAGES[@]}"; do
  IFS='|' read -r REL_PATH PKG_ID <<< "$ENTRY"
  COUNT=$((COUNT + 1))

  NUPKG="$LOCAL_FEED/$PKG_ID.$VERSION.nupkg"
  SNUPKG="$LOCAL_FEED/$PKG_ID.$VERSION.snupkg"

  printf "\n[%02d/%02d] %s %s\n" "$COUNT" "$TOTAL" "$PKG_ID" "$VERSION"

  if [[ ! -f "$NUPKG" ]]; then
    echo "  -> MISSING: $NUPKG"
    FAILED_PUSHES+=("$PKG_ID (file not found)")
    continue
  fi

  if dotnet nuget push "$NUPKG" \
      --api-key "$NUGET_API_KEY" \
      --source "$NUGET_SOURCE" \
      --skip-duplicate; then
    echo "  -> Pushed"
  else
    echo "  -> FAILED"
    FAILED_PUSHES+=("$PKG_ID")
    # Do not push symbols if the main package failed
    continue
  fi

  # Push symbols (.snupkg).  A failure here is logged but does not abort.
  if [[ -f "$SNUPKG" ]]; then
    if dotnet nuget push "$SNUPKG" \
        --api-key "$NUGET_API_KEY" \
        --source "$NUGET_SOURCE" \
        --skip-duplicate 2>/dev/null; then
      echo "  -> Symbols pushed"
    else
      echo "  -> Symbols push skipped (non-fatal)"
    fi
  fi
done

echo ""
if [[ ${#FAILED_PUSHES[@]} -gt 0 ]]; then
  echo "================================================================"
  echo " PUSH INCOMPLETE ($((TOTAL - ${#FAILED_PUSHES[@]}))/$TOTAL succeeded)"
  echo " Failed packages:"
  printf '   - %s\n' "${FAILED_PUSHES[@]}"
  echo ""
  echo " Already-published packages are safe (--skip-duplicate was used)."
  echo " Fix the issue and re-run; successful pushes will be skipped."
  echo "================================================================"
  exit 1
fi

echo "================================================================"
echo " ALL DONE - $TOTAL packages published at v$VERSION"
echo "================================================================"
