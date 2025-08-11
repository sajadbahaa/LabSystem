
namespace LAB.ApiClient.Data
{
    public record AnalysieDto
    (
         int AnalyssisID ,
         short CategoryID ,
         string AnylysisName ,
         string Unit ,
         string Range ,
         decimal Price ,
         short Duration ,
         string UserID,
         List<short> DeviceID
    );
}
