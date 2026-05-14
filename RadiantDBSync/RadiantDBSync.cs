using System.Collections.Generic;

namespace RadiantSync
{

    /// <summary>
    /// Gets data from RadiantDatabase based on the provided TableModel
    /// </summary>
    public class RadiantDBSync
    {
        private string DBConnectionString;

        public RadiantDBSync(string DBConnectionString)
        {
            this.DBConnectionString = DBConnectionString;
        }

        public List<T> GetItems<T>() where T : TableModel, new()
        {   
            return new TableContext<T>(DBConnectionString).GetItems();
        }

        public List<Operator> GetOperators()
        {
            return GetItems<Operator>();
        }

        public List<POS_Shift> GetShifts()
        {
            return GetItems<POS_Shift>();
        }
    }
}

