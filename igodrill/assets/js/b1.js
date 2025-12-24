//******************************************************************************
//
// 銀星囲碁ドリル 【B-1】バックナンバー一覧
// 
// 最終更新日: 2015/05/27
//
//******************************************************************************

function debug(str) {
	console.log(str);
}

//==============================================================================
// ロード時読み込み
//==============================================================================
$(function() {
	debug("b1::ready:");

	// アプリの初期化
	initApp(false);
	
	// 「トップページ」
	$('#backnumber_header_btn').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		changePage(PAGE_A1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
	});

	// バックナンバーの生成
	createBackNumber();

	// ボタン効果の設定
	setupButton();

});

function createBackNumber() {
	var BACKNUMBER_MAX = 5;
/*
	<ul id="backnumber_list">
		<li id="201503" class="btn"    ><div class="issue_name issue03"></div></li>
		<li id="201502" class="btn"    ><div class="issue_name issue02"></div><div class="unaccess"></div></li>
		<li id="201501" class="btn"    ><div class="issue_name issue01"></div></li>
		<li             class="nothing"></li>
		<li             class="nothing"></li>
	</ul>
*/
	var str = '';
	//str += '<ul id="backnumber_list">';
	
	var sIdx = $.inArray(mst_latestOpenID, mst_issue_list);
	a_backnumber = mst_issue_list.splice(0, sIdx);	// 今月分はバックナンバーに含めない
	trace(mst_issue_list);
	trace(sIdx);
	trace(a_backnumber);
	
	for (var i=a_backnumber.length-1; i >= 0; i--) {
		
		var issueStr = ('' + a_backnumber[i]).substring(4);
		if ($.inArray(a_backnumber[i], mst_user_backnumber_list) !== -1) {
			str += '<li id="' + a_backnumber[i] + '" class="btn enabled" ><div class="issue_name issue' + issueStr + '"></div></li>';
		} else {
			str += '<li id="' + a_backnumber[i] + '" class="btn disabled"><div class="issue_name issue' + issueStr + '"></div><div class="unaccess"></div></li>';
		}
	}
	for (var i=a_backnumber.length; i < BACKNUMBER_MAX; i++) {
		trace(i);
		str += '<li             class="nothing"></li>';
	}
	
	//str += '</ul>';
	//$('#backnumber_list').append(str);
	$('#backnumber_list').html(str);
	
	
	$('#backnumber_list li.enabled').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		changePage(PAGE_C1, $(this).attr('id'), g_ss.selectedLevel, g_ss.selectedQuiz);
	});
	
}
