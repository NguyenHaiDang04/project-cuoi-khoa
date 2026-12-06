using System;
using System.Data;
using static NovaCenter.DAL.Db;

namespace NovaCenter.DAL
{
    internal sealed class FeedbackRepository
    {
        public int Insert(int userId, string type, string module, string title, string detail,
            string fileName, byte[] image)
        {
            return Identity(@"INSERT dbo.GopY(TaiKhoanId,Loai,ChucNang,TieuDe,NoiDung,TenAnh,Anh)
                OUTPUT INSERTED.Id VALUES(@user,@type,@module,@title,@detail,@name,@image)",
                P("@user",userId), P("@type",type), P("@module",module), P("@title",title),
                P("@detail",detail), P("@name",fileName),
                new System.Data.SqlClient.SqlParameter("@image", SqlDbType.VarBinary, -1) {
                    Value = (object)image ?? DBNull.Value
                });
        }

        public DataTable List(int userId, bool admin)
        {
            return Read(@"SELECT g.Id,g.NgayGui,t.HoTen AS NguoiGui,g.Loai,g.ChucNang,g.TieuDe,g.TrangThai
                FROM dbo.GopY g JOIN dbo.TaiKhoan t ON t.Id=g.TaiKhoanId
                WHERE @admin=1 OR g.TaiKhoanId=@user ORDER BY g.Id DESC",
                P("@admin",admin), P("@user",userId));
        }

        public DataTable Detail(int id, int userId, bool admin)
        {
            return Read(@"SELECT Id,NoiDung,TenAnh,Anh,TrangThai FROM dbo.GopY
                WHERE Id=@id AND (@admin=1 OR TaiKhoanId=@user)",
                P("@id",id), P("@admin",admin), P("@user",userId));
        }

        public void UpdateStatus(int id, string status)
        {
            if (Execute("UPDATE dbo.GopY SET TrangThai=@status WHERE Id=@id", P("@status",status), P("@id",id)) != 1)
                throw new InvalidOperationException("Phản hồi không còn tồn tại.");
        }
    }
}
