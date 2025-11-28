namespace MapStruct.Lib;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
public class MapperAttribute : Attribute
{
    public ReportingPolicy unmappedSourcePolicy = ReportingPolicy.Ignore;
    public ReportingPolicy unmappedTargetPolicy = ReportingPolicy.Warn;
    public ReportingPolicy typeConversionPolicy = ReportingPolicy.Ignore;

    public String ImplementationName = "<CLASS_NAME>Impl";
    public String ImplementationNamespace = "<NAMESPACE>";
}