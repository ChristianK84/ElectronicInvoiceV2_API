using ElectronicInvoiceV2_API.Models;
using Microsoft.AspNetCore.Hosting.Server;
using System;
using System.Data;

namespace ElectronicInvoiceV2_API.Helpers
{
    public class UserHelper
    {

        public static bool isAuthorized(string username)
        {

            try
            {
                string qValidarUsuario = $"SELECT * FROM useraccess WHERE login = '{username}' and access = 'S'";
                DataTable dtUser = DataAccess.FromQueryDatatable(qValidarUsuario,"Finances");

                return dtUser.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public static bool IsAuthorizedToken(string token, out string username)
        {
            username = null;
            try
            {
                // Ajusta el nombre de la tabla y campos según tu BD
                string query = $"SELECT login FROM useraccesstoken WHERE token = '{token}'";

                DataTable dt = DataAccess.FromQueryDatatable(query, "Finances");

                if (dt.Rows.Count > 0)
                {
                    username = dt.Rows[0]["login"].ToString();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }


    }
}
