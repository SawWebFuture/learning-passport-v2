using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Learning.Mlx.DataAccess.Entities;

namespace Tests
{
    [TestClass]
    public class SecurityTests
    {
        private TestEntities testEntities;
        private MlxContainer db;
        [TestInitialize]
        public void Init()
        {
            this.testEntities = TestEntities.GetInstance();
            this.db = this.testEntities.Db;
        }
        [TestMethod]
        [ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        public void UniversityCreationByNormalUser()
        {
            this.db.spAddOrganization("test", "", this.testEntities.Student.UserId);
        }
    }
}
