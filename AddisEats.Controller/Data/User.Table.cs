namespace AddisEats.Data;


using AddisEats.Entity;

public class UsersTable
{
    public static List<UserEntity> users = new List<UserEntity> {
        new UserEntity( id : "1",  UserName : "Ela" ,  Role : "Customer",  PasswordHash : "$2b$10$on/DnJcKkNV782gPu3lyc.NPh4x.Yucfi5bLCUy483qzEyCwlmkZ."),
        new UserEntity( id : "2" ,  UserName: "Ela" ,  Role : "Admin",  PasswordHash : "$2b$10$on/DnJcKkNV782gPu3lyc.NPh4x.Yucfi5bLCUy483qzEyCwlmkZ."),
        new UserEntity( id : "21",  UserName : "Ela",  Role : "Customer",  PasswordHash : "$2b$10$on/DnJcKkNV782gPu3lyc.NPh4x.Yucfi5bLCUy483qzEyCwlmkZ."),
        new UserEntity( id  : "22",  UserName : "Ela",  Role: "Customer" ,  PasswordHash : "$2b$10$on/DnJcKkNV782gPu3lyc.NPh4x.Yucfi5bLCUy483qzEyCwlmkZ.")
    };
}