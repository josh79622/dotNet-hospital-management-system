using System;

public class Member
{
    public int id { get; set; }
    public string name { get; set; }
    public string email { get; set; }
    public string phone { get; set; }
    public string address { get; set; }
    public string role { get; set; }
    public bool isActive { get; set; }
    public string password { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType()) return false;

        Member other = (Member) obj;
        return id == other.id && name == other.name && email == other.email &&
            phone == other.phone && address == other.address && role == other.role &&
            isActive == other.isActive && password == other.password;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(id, name, email, phone, address, role, isActive, password);
    }
}
