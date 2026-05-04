namespace DemoMyWebAPI
{
    public class CustomMiddleware
    {
        //here i will declare a middleware that will be regiostered in program.cs


        private readonly RequestDelegate _Next;
        public CustomMiddleware( RequestDelegate next)
        {
            _Next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            Console.WriteLine( "Request recieved...!!!");

            await _Next(context);

            Console.WriteLine("Response Sent...!!");

        }
    }
}
