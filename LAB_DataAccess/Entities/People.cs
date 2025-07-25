namespace LAB_DataAccess.Entities;

public class People
{
    public int PersonID { get; set; }
    public byte? Age { get; set; }
    public string? Name { get; set; }
    public byte? gender { get; set; }
    public string? Phone { get; set; }


    public Patients? Patient { get; set; }
    public Doctors? Doctor { get; set; }
}
