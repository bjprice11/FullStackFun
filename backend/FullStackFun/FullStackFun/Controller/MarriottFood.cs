using FullStackFun.Data;
using Microsoft.AspNetCore.Mvc;

namespace FullStackFun.Controller;

[Route("api/[controller]")]
[ApiController]
public class MarriottFood:ControllerBase
{
    private FoodDbContext _foodContext;
    
    public MarriottFood(FoodDbContext temp)
    {
        _foodContext = temp;
    }
    
    [HttpGet(Name = "GetMarriottFood")]
    public IEnumerable<Data.MarriottFood> Get()
    {
        var foodList = _foodContext.Foods.ToList();
        return foodList;
    }
}