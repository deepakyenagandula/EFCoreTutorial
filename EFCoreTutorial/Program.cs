using EFCoreTutorial.Data;
using EFCoreTutorial.Models;
using Microsoft.EntityFrameworkCore;

public class MainClass
{

     static void Main()
     {
         string _dbConnString = "Data Source=localhost\\SQLEXPRESS03;Initial Catalog=EmployeeMngt_EFCorePractice;Integrated Security=True;Encrypt=False";
     
         //Environment.SetEnvironmentVariable(Constants.dbConnStringKey, _dbConnString);

        using (AppDbContext appDbCtx = new AppDbContext())
        {
            //appDbCtx.Database.BeginTransaction();
            // you will get the id in the manager.Id
            //Manager manager = new Manager()
            //{
            //    FirstName = "Shashank",
            //    LastName = "Yenagandula"
            //};

            //var x = appDbCtx.Managers.FirstOrDefault();

            //appDbCtx.Database.CommitTransaction();
            //x.FirstName = "Sandhya";
            ////appDbCtx.Managers.up
            //int y = appDbCtx.SaveChanges();

            // Using update method

            //Manager m = new Manager()
            //{
            //    FirstName = "eradicate"
            //};

            //appDbCtx.Managers.Update(m); 
            // Manager m = new Manager()
            // {
            //     ManagerId = 1,
            //     FirstName = "Test",
            //     LastName = "Test"
            // };

            // var e = appDbCtx.Update(m);

            // appDbCtx.Managers.ExecuteDelete(m);

            //int r = appDbCtx.SaveChanges();


            List<Manager> managers = appDbCtx.Managers.ToList();

            // deleting test
            appDbCtx.Managers.ExecuteUpdate(manager => manager.SetProperty(e => e.FirstName, ""));
            appDbCtx.SaveChanges();

        }
     }


}


