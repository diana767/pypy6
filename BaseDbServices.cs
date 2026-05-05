using Day6ForRub1.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6ForRub1
{
    public class BaseDbServices
    {
        private BaseDbServices()
        {
            context = new Day6RubForContext();
        }
        public static BaseDbServices instance;
        public static BaseDbServices Instance
        {
            get
            {
                if (instance == null)
                    instance = new BaseDbServices();

                return instance;

            }

        }
        private Day6RubForContext context;
        public Day6RubForContext Context => context;
    }
}
