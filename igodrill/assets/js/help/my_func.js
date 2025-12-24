var qstring;
function analytics_query()
{
	var url = location.href;
	var query = new Array();
	query = url.split("?"); 
	
	if ( !!query[1] )
	{
		var querys = new Array();
		querys = query[1].split("&");
		var qcount = querys.length;
		qstring = new Array();
		var temporary_text = new Array();
		var hash_name;
		for(count=0; count<qcount; count++)
		{
			temporary_text = querys[count].split("=");
			hash_name = temporary_text[0];
			qstring[hash_name] = temporary_text[1];
		}
	}
}
if(navigator.platform == "Nintendo 3DS")
	document.write("<link rel=\"stylesheet\" type=\"text/css\" href=\"./css/style_3ds.css\" media=\"all\">");

$(document).ready(function () {
	var i;
	//ldImgM Setup
	for(i=0; i < $("div.ldImgM img").length; i++){
		$("div.ldImgM").eq(i).css("width", ($("div.ldImgM img").eq(i).attr("width"))).css("height", ($("div.ldImgM img").eq(i).attr("height")));
		$("div.ldImgM").eq(i).wrap('<div class="ldImgMRoot"></div>');
		$("div.ldImgMRoot").eq(i).css("width", ($("div.ldImgM img").eq(i).attr("width"))).css("height", ($("div.ldImgM img").eq(i).attr("height")));
		$("div.ldImgM").eq(i).css("background-position", ($("div.ldImgM img").eq(i).attr("width")/2-64)+"px "+($("div.ldImgM img").eq(i).attr("height")/2-64)+"px");
		
		$("div.ldImgM img").eq(i).load(function(){
			$(this).fadeIn(500);
		});
	}
	
	//textarea Disabled Change
	for(i = 1; i <= 3; i++){
		if($("#txAreaCheck"+i).attr("checked")){
			$("#txArea"+i).attr("disabled", false);
		}
		else
			$("#txArea"+i).hide();
	}
});

function txtCtl(chkBox, txArea){
	if($(chkBox).attr("checked")){
		$(txArea).attr("disabled", false);
		$(txArea).slideToggle(500);
	}
	else{
		$(txArea).val("");
		$(txArea).attr("disabled", true);
		$(txArea).slideToggle(500);
	}
}

$(function(){
	$("a img").hover(function(){
		$(this).attr('src', $(this).attr('src').replace('_normal.', '_over.'));
	}, function(){
		$(this).attr('src', $(this).attr('src').replace('_over.', '_normal.'));
	});
});

function contentsShow(item){
	if(navigator.platform == "Nintendo 3DS")
		$(item).show();
	else
		$(item).slideToggle(500);
}
function allOpen(){
	var i, t;
	if(navigator.platform == "Nintendo 3DS")
		t = 0;
	else
		t = 500;
	
	for(i = 1; i <= 9; i++){
		if($('#item'+i).css("display") == "none")
			$('#item'+i).slideToggle(t);
	}
}
