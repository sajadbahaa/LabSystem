namespace LAB_DataAccess.Entities;

public class Doctors
{
    public short DoctorID { get; set; }
    public int PersonID { get; set; }
    public DateTime CreateAt { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser? User { get; set; }
    public short SpecialzeID { get; set; }

    public ICollection<Orders>? OrdersAnalacyces { get; set; }
    public Speciliazees? Speciliaze { get; set; }
    public People? Person { get; set; }
}
