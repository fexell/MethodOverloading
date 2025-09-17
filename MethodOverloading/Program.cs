
namespace MethodOverloading {
    internal class Program {
        static string FormatName( string first, string last ) {
            return $"{first} {last}";
        }

        static string FormatName( string first, string middle, string last ) {
            return $"{first} {middle} {last}";
        }

        static string FormatName( string first, string last, bool uppercase ) {
            var full = $"{first} {last}";

            return uppercase ? full.ToUpper() : full;
        }

        static void Main(string[] args) {
            Console.WriteLine( FormatName( "Felix", "Cervin" ) );
            Console.WriteLine( FormatName( "Felix", "Michael", "Cervin" ) );
            Console.WriteLine( FormatName( "Felix", "Cervin", true ) );
        }
    }
}