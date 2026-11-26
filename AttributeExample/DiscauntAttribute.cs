namespace AttributeExample
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    class DiscauntAttribute : Attribute
    {
        public byte Value { get; }

        public DiscauntAttribute(byte value)
        {
            Value = value;    
        }

        public bool IsAddable { get; init; }
    }
}
