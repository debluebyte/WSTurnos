using DentalSystem.Cross.Domain;
using DentalSystem.Infraestructure.DA.Conection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Infraestructure.Repositories.Common
{
    public abstract class RepositoryBase<T> where T : class, IEntityBase<T>, new()
    {
        protected DABase<T> da;

        public RepositoryBase()
        {
            da = new DABase<T>();
        }

        public abstract T Map(DataRow dr);

        public virtual List<T> GetAll()
        {
            try
            {
                List<T> list = null;
                DataSet ds = da.GetAll();

                if (ds.Tables.Count > 0)
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        list = new List<T>();
                        foreach (DataRow item in ds.Tables[0].Rows)
                        {
                            T it = new T();
                            list.Add(this.Map(item));
                        }
                    }

                return list;
            }
            catch { throw; };
        }

        public virtual List<T> GetAllNotNull()
        {
            try
            {
                List<T> list = new List<T>();
                DataSet ds = da.GetAll();

                list = new List<T>();
                foreach (DataRow item in ds.Tables[0].Rows)
                {
                    T it = new T();
                    list.Add(this.Map(item));
                }

                return list;
            }
            catch { throw; };
        }

        public virtual T Get(int id)
        {
            try
            {
                DataSet ds = da.GetById(id);

                if (ds.Tables.Count > 0)
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        T it = new T();
                        return this.Map(ds.Tables[0].Rows[0]);
                    }

                return null;
            }
            catch { throw; };
        }

        public void Delete(int id)
        {
            try
            {
                da.Delete(id);
            }
            catch { throw; };
        }
    }
}