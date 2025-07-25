
namespace LAB_Buisness.DTOs
{
    public  class SubOrderAnalayzePatientDtos
    {
        public int OrderID { get; set; }
        public AnalzePatientDtos analycesPatients { get; set; } = null!;
    }
}