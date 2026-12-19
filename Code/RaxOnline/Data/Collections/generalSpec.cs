
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Data;

namespace RaxOnline.Data
{
    public partial class generalspec// : generalspec
    {
        public Object this[int index]
        {
            set
            {
                switch (index)
                {
                    case 0:

                        this._2gnw = (String)value;
                        break;
                    case 1:
                        this._3gnw = (String)value;
                        break;
                    case 2:
                        this.announced = (value != null) ? DateTime.Parse(value.ToString()) : DateTime.Today;
                        break;
                    case 3:
                        this.apps = (String)value;
                        break;
                    case 4:
                        this.camera = (String)value;
                        break;
                    case 5:
                        this.connectivity = (String)value;
                        break;
                    case 6:
                        this.dimension = (String)value;
                        break;
                    case 7:
                        this.display = (String)value;
                        break;
                    case 8:
                        this.features = (String)value;
                        break;
                    case 9:
                        this.os = (String)value;
                        break;
                    case 10:
                        this.size = (String)value;
                        break;
                    case 11:
                        this.status = (bool)value;
                        break;
                    case 12:
                        this.type = (String)value;
                        break;
                    case 13:
                        this.weight = (String)value;
                        break;
                    default:
                        break;
                }
            }
        }
    }
}