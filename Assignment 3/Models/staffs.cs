namespace Assignment_3.Models
{
    using System;
    using System.Collections.Generic;

    public partial class staffs
    {
        public staffs()
        {
            this.orders = new HashSet<orders>();
            this.staffs1 = new HashSet<staffs>();
        }

        public int staff_id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public byte active { get; set; }
        public int store_id { get; set; }
        public int? manager_id { get; set; }

        // Navigation properties
        public virtual ICollection<orders> orders { get; set; }
        public virtual ICollection<staffs> staffs1 { get; set; }
        public virtual staffs staffs2 { get; set; }

        // ? Keep only this navigation property for Store
        public virtual stores stores { get; set; }
    }
}
