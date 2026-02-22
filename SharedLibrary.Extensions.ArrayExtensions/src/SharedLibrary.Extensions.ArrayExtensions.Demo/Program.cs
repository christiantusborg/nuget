
            using QuVian.SharedLibrary.Extensions.ArrayExtensions;

            Console.WriteLine("Circular Array Navigation Demo");
            Console.WriteLine("---------------------------------");

            // Sample array
            string[] colors = { "Red", "Green", "Blue", "Yellow" };

            // Demonstrating normal navigation
            Console.WriteLine("Normal Circular Navigation:");
            for (int i = 0; i < colors.Length; i++)
            {
                string nextColor = colors.GetCircularNext(i);
                Console.WriteLine($"Current: {colors[i]}, Next: {nextColor}");
            }

            Console.WriteLine("\nTesting Edge Cases:");
            TestEdgeCases();

        static void TestEdgeCases()
        {
            try
            {
                string[] singleElementArray = { "OnlyOne" };
                Console.WriteLine($"Single Element Test: {singleElementArray.GetCircularNext(0)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Single Element Test Failed: {ex.Message}");
            }

            try
            {
                int[] emptyArray = { };
                Console.WriteLine(emptyArray.GetCircularNext(0));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Empty Array Test Failed: {ex.Message}");
            }

            try
            {
                string[] validArray = { "Apple", "Banana", "Cherry" };
                Console.WriteLine(validArray.GetCircularNext(-1));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Negative Index Test Failed: {ex.Message}");
            }

            try
            {
                string[] validArray = { "Apple", "Banana", "Cherry" };
                Console.WriteLine(validArray.GetCircularNext(5));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Out of Bounds Index Test Failed: {ex.Message}");
            }
        }
