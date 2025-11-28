namespace MapStruct.Lib;

[AttributeUsage(validOn: AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
public class MappingAttribute : Attribute
{
    public ReportingPolicy privateMethodPropertyModifier = ReportingPolicy.Warn;

    public required String target;

    public String source = "";

    public String dateFormat = "";
    
    public String numberFormat = "";

    public String constant = "";
    
    public String expression = "";
    
    public String defaultExpression = "";

    public bool ignore = false;
}