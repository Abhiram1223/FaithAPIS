namespace AspNetEmpty
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);//default services are being added here create a bulider with deafult services
            var app = builder.Build();// this line goes and builds the server // these two lines are coverting application  into web application
            string key1= app.Configuration["Keys:MyKey"];
            string key2 = app.Configuration["Keys:TestKey:TestKey"];
            app.MapGet("/Key", () => key1 + "-" + key2); // minimal api.
            
            app.Run();// go and run the server after line 8.
        }
    }
}
