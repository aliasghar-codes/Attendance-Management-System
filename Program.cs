using System.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();


var app = builder.Build();

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

using (SqlConnection connection = new SqlConnection(connectionString))
{
    try
    {
        connection.Open();
        System.Diagnostics.Debug.WriteLine("system.diagnostics: Connection successful.");
        app.Logger.LogInformation(" applogger: Connection successful.");
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine("Connection failed: " + ex.Message);
        app.Logger.LogInformation("Connection failed: " + ex.Message);
    }
    finally
    {
        if (connection.State == System.Data.ConnectionState.Open)
        {
            connection.Close();
        }
    }
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();