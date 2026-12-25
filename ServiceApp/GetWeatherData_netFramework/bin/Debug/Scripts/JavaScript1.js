function doDate() {
    var str = "";
    var strTime = "";
    var strDayWeek = "";
    var strDayMonth = "";

    var days = new Array("SUN", "MON", "TUE", "WED", "THU", "FRI", "SAT");
    var daysLong = new Array("SUNDAY", "MONDAY", "TUESDAY", "WEDNESDAY", "THURSDAY", "FRIDAY", "SATURDAY");
    var months = new Array("JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC");

    var now = new Date();

  //  str += days[now.getDay()] + "  " + now.getDate() + "  " + months[now.getMonth()] + "  " + now.getFullYear() + "</br >" + ('0' + now.getHours()).substr(-2) + ":" + ('0' + now.getMinutes()).substr(-2) + ":" + ('0' + now.getSeconds()).substr(-2);
  //  document.getElementById("todaysDate").innerHTML = str;

    strTime = ('0' + now.getHours()).substr(-2) + ":" + ('0' + now.getMinutes()).substr(-2) + ":" + ('0' + now.getSeconds()).substr(-2);
    document.getElementById("currentTime").innerHTML = strTime;

    strDayWeek = daysLong[now.getDay()];
    document.getElementById("dayOfWeek").innerHTML = strDayWeek;

    strDayMonth = now.getDate() + "  " + months[now.getMonth()];
    document.getElementById("dateDayMonth").innerHTML = strDayMonth;

    x += 1;
    if (x>(60*15)) {
        refreshIt();
    }

}

function refreshIt() {
    document.location.reload();
}

var x = 0;
setInterval(doDate, 1000);

