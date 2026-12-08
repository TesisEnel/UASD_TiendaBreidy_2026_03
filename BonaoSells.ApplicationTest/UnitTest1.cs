namespace BonaoSells.ApplicationTest
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            var dto = new BonaoSells.Application.DTOs.CategoriaDto { Nombre = "General" };
            Assert.Equal("General", dto.Nombre);
        }
    }
}
