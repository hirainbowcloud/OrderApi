namespace OrderApi.Enums
{
    public enum OrderStatus : byte
    {
        Unpaid = 0,     // 待付款
        Paid = 1,       // 已付款
        Cancelled = 2   // 已取消
    }

    public enum Payment : byte
    {
        Cash = 0,       // 現金
        CreditCard = 1  // 信用卡
    }
}
