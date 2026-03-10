using BizSecureDemo22180072.Data;
using BizSecureDemo22180072.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BizSecureDemo22180072.Controllers;

[Authorize]
public class SearchController : Controller
{
    private readonly AppDbContext _db;

    public SearchController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Results(string keyword)
    {
        // // Уязвим код (SQL Injection) - закоментиран след fix
        // var sql = $"SELECT * FROM Orders WHERE Title LIKE '%{keyword}%'";
        //
        // var results = new List<Order>();
        // var conn = _db.Database.GetDbConnection();
        // await conn.OpenAsync();
        // using var cmd = conn.CreateCommand();
        // cmd.CommandText = sql;
        // using var reader = await cmd.ExecuteReaderAsync();
        // while (await reader.ReadAsync())
        // {
        //     results.Add(new Order
        //     {
        //         Id = reader.GetInt32(reader.GetOrdinal("Id")),
        //         UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
        //         Title = reader.GetString(reader.GetOrdinal("Title")),
        //         Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
        //         CreatedAtUtc = reader.GetDateTime(reader.GetOrdinal("CreatedAtUtc"))
        //     });
        // }
        // await conn.CloseAsync();
        //
        // return View(results);

        // Защитен код - параметризирана заявка
        var sql = "SELECT * FROM Orders WHERE Title LIKE @keyword";
        var param = new SqlParameter("@keyword", $"%{keyword}%");
        var results = await _db.Orders
            .FromSqlRaw(sql, param)
            .ToListAsync();
        return View(results);
    }
}
