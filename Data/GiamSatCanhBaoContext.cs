using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GiamSat_CanhBao.Data;

public partial class GiamSatCanhBaoContext : DbContext
{
    public GiamSatCanhBaoContext()
    {
    }

    public GiamSatCanhBaoContext(DbContextOptions<GiamSatCanhBaoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Canhbao> Canhbaos { get; set; }

    public virtual DbSet<Chitietcanhbao> Chitietcanhbaos { get; set; }

    public virtual DbSet<ChuongtrinhDt> ChuongtrinhDts { get; set; }

    public virtual DbSet<Giangvien> Giangviens { get; set; }

    public virtual DbSet<Ketquahoctap> Ketquahoctaps { get; set; }

    public virtual DbSet<Loaicanhbao> Loaicanhbaos { get; set; }

    public virtual DbSet<Lop> Lops { get; set; }

    public virtual DbSet<Monhoc> Monhocs { get; set; }

    public virtual DbSet<Monhoctruoc> Monhoctruocs { get; set; }

    public virtual DbSet<Nganh> Nganhs { get; set; }

    public virtual DbSet<Phuhuynh> Phuhuynhs { get; set; }

    public virtual DbSet<Sinhvien> Sinhviens { get; set; }

    public virtual DbSet<Taikhoan> Taikhoans { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-F87OFLO\\LOCALDB;Database=GiamSatCanhBao;Integrated Security=True; Trust Server Certificate =True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Canhbao>(entity =>
        {
            entity.HasKey(e => e.MaCanhBao).HasName("PK__canhbao__517FA29A1C15001F");

            entity.ToTable("canhbao");

            entity.Property(e => e.MaCanhBao).HasColumnName("maCanhBao");
            entity.Property(e => e.MaLoaiCanhBao).HasColumnName("maLoaiCanhBao");
            entity.Property(e => e.NamHocApDung).HasColumnName("namHocApDung");
            entity.Property(e => e.NguongGiaTri).HasColumnName("nguongGiaTri");
            entity.Property(e => e.TrangThai)
                .HasDefaultValue(true)
                .HasColumnName("trangThai");

            entity.HasOne(d => d.MaLoaiCanhBaoNavigation).WithMany(p => p.Canhbaos)
                .HasForeignKey(d => d.MaLoaiCanhBao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__canhbao__maLoaiC__60A75C0F");
        });

        modelBuilder.Entity<Chitietcanhbao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__chitietc__3213E83F6AEDB07A");

            entity.ToTable("chitietcanhbao");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.HocKy).HasColumnName("hocKy");
            entity.Property(e => e.MaCauHinh).HasColumnName("maCauHinh");
            entity.Property(e => e.MaSinhVien)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maSinhVien");
            entity.Property(e => e.NgayLap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("ngayLap");
            entity.Property(e => e.NoiDung).HasColumnName("noiDung");

            entity.HasOne(d => d.MaCauHinhNavigation).WithMany(p => p.Chitietcanhbaos)
                .HasForeignKey(d => d.MaCauHinh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__chitietca__maCau__656C112C");

            entity.HasOne(d => d.MaSinhVienNavigation).WithMany(p => p.Chitietcanhbaos)
                .HasForeignKey(d => d.MaSinhVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__chitietca__maSin__6477ECF3");
        });

        modelBuilder.Entity<ChuongtrinhDt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__chuongtr__3213E83F5E6663EC");

            entity.ToTable("chuongtrinhDT");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.HocKyDuKien).HasColumnName("hocKyDuKien");
            entity.Property(e => e.MaMonHoc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maMonHoc");
            entity.Property(e => e.MaNganh)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maNganh");
            entity.Property(e => e.MonBatBuoc)
                .HasDefaultValue(true)
                .HasColumnName("monBatBuoc");

            entity.HasOne(d => d.MaMonHocNavigation).WithMany(p => p.ChuongtrinhDts)
                .HasForeignKey(d => d.MaMonHoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__chuongtri__maMon__44FF419A");

            entity.HasOne(d => d.MaNganhNavigation).WithMany(p => p.ChuongtrinhDts)
                .HasForeignKey(d => d.MaNganh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__chuongtri__maNga__440B1D61");
        });

        modelBuilder.Entity<Giangvien>(entity =>
        {
            entity.HasKey(e => e.MaGiangVien).HasName("PK__giangvie__ADC1339C8BA8CB60");

            entity.ToTable("giangvien");

            entity.Property(e => e.MaGiangVien)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maGiangVien");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Hoten)
                .HasMaxLength(100)
                .HasColumnName("hoten");
            entity.Property(e => e.MaNganh)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maNganh");
            entity.Property(e => e.MaTaiKhoan).HasColumnName("maTaiKhoan");
            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("sdt");

            entity.HasOne(d => d.MaNganhNavigation).WithMany(p => p.Giangviens)
                .HasForeignKey(d => d.MaNganh)
                .HasConstraintName("FK__giangvien__maNga__48CFD27E");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithMany(p => p.Giangviens)
                .HasForeignKey(d => d.MaTaiKhoan)
                .HasConstraintName("FK__giangvien__maTai__47DBAE45");
        });

        modelBuilder.Entity<Ketquahoctap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ketquaho__3213E83F230DAB4B");

            entity.ToTable("ketquahoctap");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DiemChu)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("diemChu");
            entity.Property(e => e.DiemQuaTrinh).HasColumnName("diemQuaTrinh");
            entity.Property(e => e.DiemSo).HasColumnName("diemSo");
            entity.Property(e => e.DiemThi).HasColumnName("diemThi");
            entity.Property(e => e.HocKy).HasColumnName("hocKy");
            entity.Property(e => e.LanHoc)
                .HasDefaultValue(1)
                .HasColumnName("lanHoc");
            entity.Property(e => e.MaMonHoc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maMonHoc");
            entity.Property(e => e.MaSinhVien)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maSinhVien");
            entity.Property(e => e.NamHoc)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("namHoc");
            entity.Property(e => e.PhanTramThi)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("phanTramThi");
            entity.Property(e => e.PhanTranKt)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("phanTranKt");

            entity.HasOne(d => d.MaMonHocNavigation).WithMany(p => p.Ketquahoctaps)
                .HasForeignKey(d => d.MaMonHoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ketquahoc__maMon__5812160E");

            entity.HasOne(d => d.MaSinhVienNavigation).WithMany(p => p.Ketquahoctaps)
                .HasForeignKey(d => d.MaSinhVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ketquahoc__maSin__571DF1D5");
        });

        modelBuilder.Entity<Loaicanhbao>(entity =>
        {
            entity.HasKey(e => e.MaLoaiCanhBao).HasName("PK__loaicanh__034A4C6C4798477E");

            entity.ToTable("loaicanhbao");

            entity.Property(e => e.MaLoaiCanhBao).HasColumnName("maLoaiCanhBao");
            entity.Property(e => e.TenCanhBao)
                .HasMaxLength(255)
                .HasColumnName("tenCanhBao");
        });

        modelBuilder.Entity<Lop>(entity =>
        {
            entity.HasKey(e => e.MaLop).HasName("PK__lop__261ECAE384DE6599");

            entity.ToTable("lop");

            entity.Property(e => e.MaLop)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maLop");
            entity.Property(e => e.MaCvht)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maCVHT");
            entity.Property(e => e.MaNganh)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maNganh");
            entity.Property(e => e.NienKhoa)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("nienKhoa");

            entity.HasOne(d => d.MaCvhtNavigation).WithMany(p => p.Lops)
                .HasForeignKey(d => d.MaCvht)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__lop__maCVHT__4CA06362");

            entity.HasOne(d => d.MaNganhNavigation).WithMany(p => p.Lops)
                .HasForeignKey(d => d.MaNganh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__lop__maNganh__4BAC3F29");
        });

        modelBuilder.Entity<Monhoc>(entity =>
        {
            entity.HasKey(e => e.MaMonHoc).HasName("PK__monhoc__990DDC6BB3E0CB1D");

            entity.ToTable("monhoc");

            entity.Property(e => e.MaMonHoc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maMonHoc");
            entity.Property(e => e.SoTinChi).HasColumnName("soTinChi");
            entity.Property(e => e.TenMonHoc)
                .HasMaxLength(100)
                .HasColumnName("tenMonHoc");
        });

        modelBuilder.Entity<Monhoctruoc>(entity =>
        {
            entity.HasKey(e => e.MamonhocHt).HasName("PK__monhoctr__AD0F4CC973A0DDE2");

            entity.ToTable("monhoctruoc");

            entity.Property(e => e.MamonhocHt)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("mamonhoc_ht");
            entity.Property(e => e.MaMonHocTruoc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maMonHocTruoc");

            entity.HasOne(d => d.MaMonHocTruocNavigation).WithMany(p => p.Monhoctruocs)
                .HasForeignKey(d => d.MaMonHocTruoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__monhoctru__maMon__3D5E1FD2");
        });

        modelBuilder.Entity<Nganh>(entity =>
        {
            entity.HasKey(e => e.MaNganh).HasName("PK__nganh__4E0C0217A6055A31");

            entity.ToTable("nganh");

            entity.Property(e => e.MaNganh)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maNganh");
            entity.Property(e => e.TenKhoa)
                .HasMaxLength(50)
                .HasDefaultValue("Khoa Công nghệ thông tin")
                .HasColumnName("tenKhoa");
            entity.Property(e => e.TenNganh)
                .HasMaxLength(100)
                .HasColumnName("tenNganh");
        });

        modelBuilder.Entity<Phuhuynh>(entity =>
        {
            entity.HasKey(e => e.MaPhuHuynh).HasName("PK__phuhuynh__3879B4A06CFB9922");

            entity.ToTable("phuhuynh");

            entity.Property(e => e.MaPhuHuynh).HasColumnName("maPhuHuynh");
            entity.Property(e => e.HoTen)
                .HasMaxLength(100)
                .HasColumnName("hoTen");
            entity.Property(e => e.MaSinhVien)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maSinhVien");
            entity.Property(e => e.MaTaiKhoan).HasColumnName("maTaiKhoan");

            entity.HasOne(d => d.MaSinhVienNavigation).WithMany(p => p.Phuhuynhs)
                .HasForeignKey(d => d.MaSinhVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__phuhuynh__maSinh__5441852A");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithMany(p => p.Phuhuynhs)
                .HasForeignKey(d => d.MaTaiKhoan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__phuhuynh__maTaiK__534D60F1");
        });

        modelBuilder.Entity<Sinhvien>(entity =>
        {
            entity.HasKey(e => e.MaSinhVien).HasName("PK__sinhvien__D9B6EE6045C0BC73");

            entity.ToTable("sinhvien");

            entity.Property(e => e.MaSinhVien)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maSinhVien");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.GioiTinh)
                .HasMaxLength(3)
                .HasColumnName("gioiTinh");
            entity.Property(e => e.HoTen)
                .HasMaxLength(100)
                .HasColumnName("hoTen");
            entity.Property(e => e.MaLop)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("maLop");
            entity.Property(e => e.MaTaiKhoan).HasColumnName("maTaiKhoan");
            entity.Property(e => e.NgaySinh).HasColumnName("ngaySinh");

            entity.HasOne(d => d.MaLopNavigation).WithMany(p => p.Sinhviens)
                .HasForeignKey(d => d.MaLop)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__sinhvien__maLop__5070F446");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithMany(p => p.Sinhviens)
                .HasForeignKey(d => d.MaTaiKhoan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__sinhvien__maTaiK__4F7CD00D");
        });

        modelBuilder.Entity<Taikhoan>(entity =>
        {
            entity.HasKey(e => e.MaTaiKhoan).HasName("PK__taikhoan__8FFF6A9DA9F5FDEF");

            entity.ToTable("taikhoan");

            entity.HasIndex(e => e.TenDangNhap, "UQ__taikhoan__59267D4A7F1F43BD").IsUnique();

            entity.Property(e => e.MaTaiKhoan).HasColumnName("maTaiKhoan");
            entity.Property(e => e.MatKhauHash)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("matKhauHash");
            entity.Property(e => e.TenDangNhap)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tenDangNhap");
            entity.Property(e => e.TrangThai)
                .HasDefaultValue(true)
                .HasColumnName("trangThai");
            entity.Property(e => e.VaiTro)
                .HasMaxLength(50)
                .HasColumnName("vaiTro");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
