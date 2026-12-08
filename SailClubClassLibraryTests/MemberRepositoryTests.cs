using SailClubClassLibrary.Services;
using SailClubClassLibrary.Models;
using SailClubClassLibrary.Exceptions;

namespace SailClubClassLibraryTests
{
    [TestClass]
    public sealed class MemberRepositoryTests
    {
        [TestMethod]
        public void AddMemberTest()
        {
            MemberRepository mr = new MemberRepository();
            mr.AddMember(new Member("test","13245","test@test.test",false));
            Assert.AreEqual(1, mr.Count);

            Assert.ThrowsExactly<DuplicateMemberException>
                (
                ()=>mr.AddMember(new Member("test", "13245", "test@test.test", false))
                );
        }
    }
}
