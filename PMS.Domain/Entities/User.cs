using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
namespace PMS.Domain.Entities;


// 字段
// Id
// 类型
// 整数（⾃增）
// 描述
// ⽤⼾唯⼀标识
// PhoneNumber
//  Email
//  Address
//  DuluxAccountInfo
//  CreatedAt
// 字符串（
// 20
// ）
// 字符串（
// 100
// ）
// 字符串（
// 100
// ）
// 字符串（
// 20
// ）
// ⽇期时间
// 澳⼤利亚⼿机号（唯⼀）
// 可选，唯⼀
// ⽤⼾送货地址
// 关联的
//  Dulux 
// 账⼾信息
// 账⼾创建时间
public class User
{
    [Key]
    public int Id { get; set; }
    [Required]
    [StringLength(20)]
    public required string PhoneNumber { get; set; }
    [StringLength(100)]
    public required string Email { get; set; }
    [StringLength(100)]
    public required string Address { get; set; }
    [StringLength(20)]
    public required string DuluxAccountInfo { get; set; }
    public required DateTime CreatedAt { get; set; }
}