using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APICRUDSiswa.Helpers;
using APICRUDSiswa.Models;
using System.Data;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authorization;

namespace APICRUDSiswa.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SiswaController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            DB.crud("SELECT * FROM users");
            //var json = DB.parse(DB.ds.Tables[0]);

            var json = JsonConvert.SerializeObject(DB.ds.Tables[0]);
            //return Ok(json);
            return Ok(new { data = json });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Siswa siswa)
        {
            DB.crud($"INSERT INTO users VALUES (null, '{siswa.nama_lengkap}', '{siswa.username}', '{siswa.password}', '{siswa.alamat}')");
            return Ok(new { message = "Data Berhasil Ditambahkan!" });
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] Siswa siswa)
        {
            DB.crud($"UPDATE users SET nama_lengkap = '{siswa.nama_lengkap}', username = '{siswa.username}', password = '{siswa.password}', alamat = '{siswa.alamat}' WHERE id = '{id}'");
            return Ok(new { message = "Data Berhasil Diubah!" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            DB.crud($"DELETE FROM users WHERE id = '{id}'");
            return Ok(new { message = "Data Berhasil Dihapus!" });
        }

        //private readonly DB db = new DB();

        //[HttpGet]
        //public IActionResult GetAll()
        //{
        //    string sql = "SELECT * FROM users";
        //    DataTable dt = db.ExecuteQuery(sql);
        //    return Ok(dt);
        //}

        //[HttpPost]
        //public IActionResult Create([FromBody] Siswa siswa)
        //{
        //    string sql = $"INSERT INTO users (nama_lengkap, username, password, alamat) VALUES ('{siswa.nama_lengkap}', '{siswa.username}', '{siswa.password}', '{siswa.alamat}')";
        //    int result = db.ExecuteNonQuery(sql);
        //    return Ok(new { message = "Data berhasil ditambahkan", rows = result });
        //}

        //[HttpPut("{id}")]
        //public IActionResult Update(int id, [FromBody] Siswa siswa)
        //{
        //    string sql = $"UPDATE users SET nama_lengkap = '{siswa.nama_lengkap}', username = '{siswa.username}', password = '{siswa.password}', alamat = '{siswa.alamat}' WHERE id = '{id}'";
        //    int result = db.ExecuteNonQuery(sql);
        //    return Ok(new { message = "Data berhasil diubah", rows = result });
        //}

        //[HttpDelete("{id}")]
        //public IActionResult Delete(int id)
        //{
        //    string sql = $"DELETE FROM users WHERE id={id}";
        //    int result = db.ExecuteNonQuery(sql);
        //    return Ok(new { message = "Data berhasil dihapus", rows = result });
        //}
    }
}
