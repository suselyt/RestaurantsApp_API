using restaurantes_api.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace restaurantes_api.Services
{
    public class ScheduleService
    {
        private readonly model_db _context;

        public ScheduleService(model_db context)
        {
            _context = context;
        }

        //public async Task ImportSchedulesForRestaurant(int restaurantId, List<OpeningHoursPeriod> periods)
        //{
        //    if (periods != null)
        //    {
        //        foreach (var period in periods)
        //        {
        //            var schedule = new schedule
        //            {
        //                fk_restaurant = restaurantId,
        //                weekday = period.Open.Day,
        //                open_time = TimeSpan.ParseExact(period.Open.Time, "hhmm", CultureInfo.InvariantCulture),
        //                close_time = TimeSpan.ParseExact(period.Close.Time, "hhmm", CultureInfo.InvariantCulture)
        //            };

        //            _context.schedules.Add(schedule);
        //        }

        //        await _context.SaveChangesAsync();
        //    }
        //}
    }
}