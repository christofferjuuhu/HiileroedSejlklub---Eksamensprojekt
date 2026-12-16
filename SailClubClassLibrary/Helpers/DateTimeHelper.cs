namespace SailClubClassLibrary.Helpers {

    public static class DateTimeHelper
    {

        public static bool DateTimeIntervalsOverlap(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd)
        {

            //special case, exactly the same start or end of intervals
            //which the following code does not catch
            if((aStart == bStart)||(aEnd==bEnd)) { return true; }
            
            //check if 2 intervals of DateTimes overlap:
            //either if a's start is inbetween b's start or end OR
            //a's end is inbetween b's start or end
            if (((aStart > bStart) && (aStart < bEnd))||((aEnd > bStart) && (aEnd < bEnd)))
            {
                return true;
            }

            return false;
        }
    
    
    }



}