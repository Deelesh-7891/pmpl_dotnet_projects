function leftTrim(str)
{
    while (str.substring(0, 1) == ' ')
    {
        str = str.substring(1, str.length);
    }
    return str;
}
function rightTrim(str)
{
    while (str.substring(str.length - 1, str.length) == ' ')
    {
        str = str.substring(0, str.length - 1);
    }
    return str;
}
function trimAll(str)
{
    while (str.substring(0, 1) == ' ')
    {
        str = str.substring(1, str.length);
    }
    while (str.substring(str.length - 1, str.length) == ' ')
    {
        str = str.substring(0, str.length - 1);
    }
    return str;
}
function getKeyCode(e)
{
	if (window.event)
	    return window.event.keyCode;
	else if (e)
	    return e.which;
	else
	    return null;
}
function keyRestrict(e, validchars) 
{ 
	var key='', keychar='';
	key = getKeyCode(e);
	if (key == null) return true;
	keychar = String.fromCharCode(key);
	keychar = keychar.toLowerCase();
	validchars = validchars.toLowerCase();
	if (validchars.indexOf(keychar) != -1)
	    return true;
	if ( key==null || key==0 || key==8 || key==9 || key==13 || key==27 )
	    return true;
	return false;
}

function PrintRptPID() 
{
    document.getElementById("Div_button").style.display = "none";
    document.getElementById("pnl_Print").style.display = "none";
    window.print();
    document.getElementById("Div_button").style.display = "";
    document.getElementById("pnl_Print").style.display = "";
}

function PrintRpt1PID() {
    //document.getElementById("Div_button").style.display = "none";
    //document.getElementById("pnl_Print").style.display = "none";
    window.print();
    //document.getElementById("Div_button").style.display = "";
    //document.getElementById("pnl_Print").style.display = "";
}

function OpenWin(url,width,height)
{
    var left = (screen.width  - width)/2;
    var top = (screen.height - height)/2;
    window.open(url,'popUpWindow','width=' + width + ',height=' + height + ',left='+ left +',top=' + top + ', scrollbars=1,titlebar=0,toolbar=0,menubar=0,resizable=1');
}