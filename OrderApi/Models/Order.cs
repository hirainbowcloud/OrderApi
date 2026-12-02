using System;
using System.Collections.Generic;

namespace OrderApi.Models;

public partial class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    /// <summary>
    /// 0:待付款;1:已付款;2:已取消
    /// </summary>
    public byte Status { get; set; }

    /// <summary>
    /// 0:現金;1:信用卡
    /// </summary>
    public byte PaymentMethod { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
