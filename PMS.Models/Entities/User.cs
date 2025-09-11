namespace PMS.Models.Entities;

public class User
{
    public int Id { get; set; } // 用户唯一标识，自增
    public required string PhoneNumber { get; set; } // 澳大利亚手机号（唯一），最大长度20
    public string? Email { get; set; } // 可选，唯一，最大长度100
    public required string Address { get; set; } // 用户送货地址，最大长度100
    public string DuluxAccountInfo { get; set; } = null!; // 关联的 Dulux 账户信息，最大长度20
    public ICollection<Order> Orders { get; set; } = null!; // 用户的订单
    public DateTime CreatedAt { get; set; } // 账户创建时间
}