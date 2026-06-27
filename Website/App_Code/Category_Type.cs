using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Category_Type
/// </summary>
public class Category_Type
{
    public int ID { get; set; }
    public String Name { get; set; }
    
    public List<Category_Type> LayTatCa()
    {
        List<Category_Type> result = new List<Category_Type>()
            {
                //new Category_Type() { ID="Admin",Ten="Administrator", MoTa="Quản trị hệ thống" },
                new Category_Type() { ID=1,Name="Nhóm khách hàng"},
                //new Category_Type() { ID=2,Name="Lĩnh vực tư vấn" },
                new Category_Type() { ID=3,Name="Sản phẩm tư vấn"},
                new Category_Type() { ID=4,Name="Nhãn sản phẩm"},
                new Category_Type() { ID=5,Name="Trạng thái"},
            };

        return result;
    }
    public Category_Type LayTheoID(int id)
    {
        Category_Type item = LayTatCa().FirstOrDefault(b => b.ID == id);
        return item;
    }
    public string LayTenTheoID(int id)
    {
        Category_Type item = LayTatCa().FirstOrDefault(b => b.ID == id);
        if (item != null)
            return item.Name;
        else return "";
    }
}