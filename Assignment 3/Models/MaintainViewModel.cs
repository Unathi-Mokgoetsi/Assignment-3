using Assignment_3.Models;
using System.Collections.Generic;

public class StaffViewModel
{
    public int staff_id { get; set; }
    public string first_name { get; set; }
    public string last_name { get; set; }
    public string store_name { get; set; }
    public int soldItems { get; set; }
}

public class CustomerViewModel
{
    public int customer_id { get; set; }
    public string first_name { get; set; }
    public string last_name { get; set; }
    public int purchasedItems { get; set; }
}

public class MaintainViewModel
{
    public List<StaffViewModel> StaffList { get; set; }
    public List<CustomerViewModel> CustomerList { get; set; }
    public List<products> ProductList { get; set; }
    public List<brands> BrandList { get; set; }
    public List<categories> CategoryList { get; set; }
}
