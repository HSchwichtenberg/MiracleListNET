using BL;
using BO;
using Xunit;

namespace UnitTests
{
 public class CategoryManagerTest
 {
  private const string testcat = "testcat";

  public CategoryManagerTest()
  {
   Util.Init();
  }

  [Fact]
  public void Log()
  {
   var um = new UserManager("cattestuser " + System.DateTime.Now.Ticks, true);

   var c = new Category();
   c.Name = testcat;
   c.UserID = um.CurrentUser.UserID;
   var cm = new CategoryManager(um.CurrentUser.UserID);
   var c2 = cm.New(c);
   Assert.Equal(testcat, c2.Name);
  }

  [Fact]
  public async System.Threading.Tasks.Task NoProxyAcceptsGuidAndNumericUserId()
  {
   var user = new UserManager("proxytest " + System.Guid.NewGuid(), "password").CurrentUser;
   var proxy = new MiracleListNoProxy();

   var category = await proxy.CreateCategoryAsync(testcat, user.Token);
   var task = await proxy.CreateTaskAsync(new BO.Task { CategoryID = category.CategoryID, Title = "proxy task" }, user.Token);
   var byToken = await proxy.CategorySetAsync(user.Token);
   var byId = await proxy.CategorySetAsync(user.UserID.ToString());
   var taskByToken = await proxy.TaskAsync(task.TaskID, user.Token);

   Assert.Equal(user.UserID, category.UserID);
   Assert.Contains(byToken, c => c.CategoryID == category.CategoryID);
   Assert.Contains(byId, c => c.CategoryID == category.CategoryID);
   Assert.Equal(task.TaskID, taskByToken.TaskID);
  }

  [Fact]
  public async System.Threading.Tasks.Task NoProxyRejectsUnknownGuidToken()
  {
   var proxy = new MiracleListNoProxy();

   await Assert.ThrowsAsync<System.UnauthorizedAccessException>(async () => await proxy.CategorySetAsync(System.Guid.NewGuid().ToString()));
  }

  [Fact]
  public async System.Threading.Tasks.Task NoProxyRejectsExpiredGuidToken()
  {
   var user = new UserManager("expired proxytest " + System.Guid.NewGuid(), "password").CurrentUser;
   using (var ctx = new DA.Context())
   {
    var storedUser = ctx.UserSet.Find(user.UserID);
    storedUser.LastActivity = System.DateTime.Now.Subtract(UserManager.TokenValidity).AddMinutes(-1);
    ctx.UserSet.Update(storedUser);
    ctx.SaveChanges();
   }

   var proxy = new MiracleListNoProxy();
   await Assert.ThrowsAsync<System.UnauthorizedAccessException>(async () => await proxy.CategorySetAsync(user.Token));
  }

  [Fact]
  public async System.Threading.Tasks.Task NoProxyRejectsMalformedToken()
  {
   var proxy = new MiracleListNoProxy();

   await Assert.ThrowsAsync<System.FormatException>(async () => await proxy.CategorySetAsync("invalid-token"));
  }

 }
}