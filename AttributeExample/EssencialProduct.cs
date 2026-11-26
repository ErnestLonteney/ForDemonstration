namespace AttributeExample
{
    [Discaunt(10, IsAddable = true)]
    [Discaunt(20, IsAddable = true)]
    [Discaunt(50, IsAddable = true)]
    internal class EssencialProduct : Product
    {
        public DateTime ExpirationDate { get; set; }
    }
}
