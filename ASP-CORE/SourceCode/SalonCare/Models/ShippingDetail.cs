using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MovieStore.Models;
public class ShippingDetail
{
    public int ID { get; set; }
    [ForeignKey("HoaDonObj")] public int MaHoaDon { get; set; }
    public virtual HoaDon HoaDonObj { get; set; }
    [Display(Name="Tên"), Required, StringLength(150)] public string Name { get; set; }
    [Display(Name="Địa chỉ"), Required, StringLength(300)] public string Address { get; set; }
    [Display(Name="Email"), Required, EmailAddress] public string Email { get; set; }
    [Display(Name="Mobile"), Required, Phone, StringLength(20)] public string Mobile { get; set; }
    [Display(Name="Ngày giao"), DataType(DataType.Date), DisplayFormat(DataFormatString="{0:yyyy-MM-dd}", ApplyFormatInEditMode=true)]
    public DateTime ReleaseDate { get; set; }
}
