using Microsoft.EntityFrameworkCore;

namespace ExamWeb_DangNguyenDuyKhanh.Models
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<DiaNhac> DiaNhac { get; set; }
        // du lieu mau
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<DiaNhac>().HasData(
                new DiaNhac { Id = 1, TuaCD = "Nổi buồn đêm gác trọ", NgheSi = "Nghe Si 1", TrongNuoc = true, GiaBan = 100000, SoLuong = 10 },
                new DiaNhac { Id = 2, TuaCD = "Tua CD 2", NgheSi = "Nghe Si 2", TrongNuoc = false, GiaBan = 1500000, SoLuong = 5 },
                new DiaNhac { Id = 3, TuaCD = "Tua CD 3", NgheSi = "Nghe Si 3", TrongNuoc = true, GiaBan = 1200000, SoLuong = 8 }
            );
        }
    }
}
