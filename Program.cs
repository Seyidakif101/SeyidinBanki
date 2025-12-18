using Microsoft.VisualBasic;
using SeyidBank.Context;
using SeyidBank.Models;

AppDbConext context = new AppDbConext();
string Create(string name,string description)
{
    var type = new CreditType()
    {
        Name = name,
        Description = description
    };
    context.Add(type);
    var saveCount= context.SaveChanges();
    if(saveCount == 0)
    {
        return "Add olmadi!";
    }
    else
    {
        return "Add olundu!";
    }
}

CreditType GetById(int id)
{
    var query = context.creditTypes.AsQueryable();
    var type = query.FirstOrDefault(c=>c.Id==id);
    if(type is null)
    {
        throw new Exception("Notfound");
    }
    return type;
}
string Delete(int id)
{
    var type=GetById(id);
    context.creditTypes.Remove(type);
    var savecount=context.SaveChanges();
    if (savecount == 0)
    {
        return "Deletde xetta!";
    }
    else
    {
        return "Ugurlu Delete!"; 
    }

}
List<CreditType> GetAll(int page,int size)
{
    var query=context.creditTypes.Skip(page*size).Take(size).AsQueryable();
    return query.ToList();
}
string Update(int id, CreditType creditType)
{
    var type = GetById(id); 
    type.Name = creditType.Name;
    type.Description = creditType.Description;

    context.creditTypes.Update(type);
    var saveCount = context.SaveChanges();

    if (saveCount == 0)
    {
        return "Update olunmadı!";
    }
    else
    {
        return "Uğurla update olundu!";
    }
}

Console.WriteLine(Create("Ipoteka", "Dasinmaz Emlak"));

string CreatCredit(double duration,double percentage,double amount,int creditTypeId)
{
    var Cred = new Credit()
    {
        Duration = duration,
        Percentage = percentage,
        Amount = amount,
        CreditTypeId = creditTypeId
    };
    context.Add(Cred);
    var saveCount = context.SaveChanges();
    if (saveCount == 0)
    {
        return "Add olmadi!";
    }
    else
    {
        return "Add olundu!";
    }
}
Credit GetByIdCredit(int id)
{
    var query = context.Credits.AsQueryable();
    var Cred = query.FirstOrDefault(v => v.Id == id);
    if (Cred is null)
    {
        throw new Exception("Notfound");
    }
    return Cred;
}
string DeleteCredit(int id)
{
    var Cred = GetByIdCredit(id);
    context.Credits.Remove(Cred);
    var savecount = context.SaveChanges();
    if (savecount == 0)
    {
        return "Deletde xetta!";
    }
    else
    {
        return "Ugurlu Delete!";
    }

}
List<Credit> GetAllCredit(int page, int size)
{
    var query = context.Credits.Skip(page * size).Take(size).AsQueryable();
    return query.ToList();

}
string UpdateCredit(int id, Credit credit)
{
    var Cred = GetByIdCredit(id);
    Cred.Duration = credit.Duration;
    Cred.Percentage = credit.Percentage;
    Cred.Amount = credit.Amount;
    Cred.CreditTypeId = credit.CreditTypeId;
    context.Credits.Update(Cred);
    var saveCount = context.SaveChanges();
    if (saveCount == 0)
    {
        return "Update olunmadı!";
    }
    else
    {
        return "Uğurla update olundu!";
    }
}
