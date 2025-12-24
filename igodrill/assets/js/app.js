//******************************************************************************
//
// 銀星囲碁ドリル 共通処理
// 
// 最終更新日: 2015/05/15
//
//******************************************************************************

var APP_NAME = 'ssj_igo_drill';
var g_opt_speed = [500, 250];	// 問題の解答の表示スピード

//------------------------------------------------------------------------------
// ローカルストレージ
//------------------------------------------------------------------------------
var g_ls = {
	"userPlayData"		: {},	// ユーザーのプレイデータ
	"userSetting"		: {		// ユーザーの設定データ
		"opt_control"	: 0,
		"opt_speed"		: 0
	}
};
function lsExists(key) {
	if (window.localStorage.getItem(key) !== null) {
		return true;
	}
	return false;
}
function lsLoad(key) {
	var jStr = window.localStorage.getItem(key);
	var jObj = JSON.parse(jStr);
	return jObj;
}
function lsSave(key, jObj) {
	var jStr = JSON.stringify(jObj);
	window.localStorage.setItem(key, jStr);
}
function lsSave(key) {
	var jObj = {
		"userPlayData"		: g_ls.userPlayData,
		"userSetting"		: g_ls.userSetting
	};

	var jStr = JSON.stringify(jObj);
	window.localStorage.setItem(key, jStr);
}

// セーブデータの初期化（号）
function initializeSaveData(OpenID) {
	var data = [];
	//for (var i=0; i < 6; i++) {
	for (var i=0; i < mst_level_list.length; i++) {
		var drill_list = [];
		for (var j=0; j < mst_level_list[i]; j++) {
			drill_list.push(G_STATE_NONE);
		}
		data[i]	= drill_list;
	}
	
	g_ls.userPlayData[OpenID]	= data;
}
function deleteSaveData(OpenID) {
	delete g_ls.userPlayData[OpenID];
}

//------------------------------------------------------------------------------
// サーバセッション
//------------------------------------------------------------------------------
var g_ss = {
	"selectedIssue"		: "",	// 選択中の号
	"selectedLevel"		: "",	// 選択中の難易度
	"selectedQuiz"		: ""	// 選択中の問題
};


//------------------------------------------------------------------------------
// ユーザーストレージ読み込み
//------------------------------------------------------------------------------
function initApp(is_update) {
	
	if (lsExists(APP_NAME)) {
		// ローカルストレージからデータ読み込み
		var ls = lsLoad(APP_NAME);
		
		g_ls.userPlayData	= ls.userPlayData;
		g_ls.userSetting	= ls.userSetting;

		trace('localStrage有');
		trace(g_ls);
	}
	
	// サーバセッションからデータ読み込み
	if ((typeof user_issue) != 'undefined' && user_issue != null) {
		g_ss.selectedIssue	= user_issue;
		trace('サーバセット有:' + g_ss.selectedIssue);
	}
	if ((typeof user_level) != 'undefined' && user_level != null) {
		g_ss.selectedLevel	= user_level;
		trace('サーバセット有:' + g_ss.selectedLevel);
	}
	if ((typeof user_quiz) != 'undefined' && user_quiz != null) {
		g_ss.selectedQuiz	= user_quiz;
		trace('サーバセット有:' + g_ss.selectedQuiz);
	}
	
	// 最新号が無いということは、１度も通信できていないのでエラーにしておく。
	if (mst_latestOpenID == '') {
		return false;
	}
	
	readyWait();
	return true;
}


//------------------------------------------------------------------------------
// ページの遷移
//------------------------------------------------------------------------------
var PAGE_AU			= 0;
var PAGE_A1			= 1;
var PAGE_B1			= 2;
var PAGE_C1			= 3;
var PAGE_C2			= 4;
var PAGE_D1			= 5;
var PAGE_D2			= 6;
var PAGE_E1			= 7;
var PAGE_F1			= 8;
var PAGE_CAMPAIGN	= 9;
function changePage(idx, issue_id, level_id, quiz_id) {
	var urls = [
		'au.html',
		'index.html#bmb=1',
		'backnumber.html',
		'level.html',
		'drill.html',
		'quiz.html',
		'game.html',
		'help.html',
		'serial.html',
		'campaign.html',
	];
	if (location.protocol.indexOf('file:') != -1) {
		urls = g_masterUrl;
	}
	if ((typeof AU_URL) != 'undefined') {
		urls[PAGE_AU] = AU_URL;
	}
	if ((typeof SERIAL_URL) != 'undefined') {
		urls[PAGE_F1] = SERIAL_URL;
	}
	if ((typeof CAMPAIGN_URL) != 'undefined') {
		urls[PAGE_CAMPAIGN] = CAMPAIGN_URL;
	}
	
	var url = urls[idx];
	
	var data = new Object();
	switch(idx) {
		case PAGE_D2:
		case PAGE_D1:
			data['quiz_id']		= quiz_id;
		case PAGE_C2:
			data['level_id']	= level_id;
		case PAGE_C1:
			data['issue_id']	= issue_id;
		case PAGE_B1:
		case PAGE_A1:
			break;
	}
	
	// html と php を動的に切り替える
	if (location.pathname.indexOf(".html") == -1) {
		url = url.replace(/html/g, "php");
	}
	
	var form = $('<form>');
	form.attr({
		'method': 'POST',
		'action': url
	});
	
	if (location.protocol.indexOf('file:') != -1) {
		form.attr('method', 'GET');
	}

	for (var a in data) {
		form.append(
			$('<input>').attr({
				'type': 'hidden',
				'name': a,
				'value': data[a]
			})
		);
	}
	
	form.appendTo(document.body);
	
	form.submit();
}


//------------------------------------------------------------------------------
// 設定画面
//------------------------------------------------------------------------------
function createSettingPage() {
	var str = '';
	str += '<div class="modal" id="settingModal" style="display:none;">';
	str += '<div class="modalBody">';
	str += '<div class="modalMain" id="setting">';
	str += '<form>';
	str += '<table>';
	str += '<caption>-　設定　-</caption>';
	str += '<tbody>';
	str += '<tr>';
	str += '	<th>スライド操作</th>';
	if (g_ls.userSetting["opt_control"] == 0) {
		str += '	<td><input type="radio" name="opt_control" id="opt_control1" value="1"><label for="opt_control1">ON</label></td>';
		str += '	<td><input type="radio" name="opt_control" id="opt_control0" value="0" checked><label for="opt_control0">OFF</label></td>';
	} else {
		str += '	<td><input type="radio" name="opt_control" id="opt_control1" value="1" checked><label for="opt_control1">ON</label></td>';
		str += '	<td><input type="radio" name="opt_control" id="opt_control0" value="0"><label for="opt_control0">OFF</label></td>';
	}
	str += '</tr>';
	str += '<tr>';
	str += '	<th>自動再生速度</th>';
	if (g_ls.userSetting["opt_speed"] == 0) {
		str += '	<td><input type="radio" name="opt_speed" id="opt_speed1" value="1"><label for="opt_speed1">速い</label></td>';
		str += '	<td><input type="radio" name="opt_speed" id="opt_speed0" value="0" checked><label for="opt_speed0">遅い</label></td>';
	} else {
		str += '	<td><input type="radio" name="opt_speed" id="opt_speed1" value="1" checked><label for="opt_speed1">速い</label></td>';
		str += '	<td><input type="radio" name="opt_speed" id="opt_speed0" value="0"><label for="opt_speed0">遅い</label></td>';
	}
	str += '</tr>';
	str += '<tr>';
	str += '	<td colspan="3"><span id="cb_setting_end" class="btn sysBtn close">閉じる</span></td>';
	str += '</tr>';
	str += '</tbody>';
	str += '</table>';
	str += '</form>';
	str += '</div>';
	str += '</div>';
	str += '</div>';
	//$('#body').append(str);
	$('body').append(str);
	
	var elm = $('#settingModal');
	elm.find('.close').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		elm.hide();
	});
	
	/*
	elm.on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		// 何も無いところクリックで解除
		elm.hide();
	});
	$('#setting').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
	});
	*/
	$('#cb_setting').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		elm.show();
	});

	$('#cb_setting_end').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		g_ls.userSetting["opt_control"]	= $('#settingModal input[name="opt_control"]:checked').val();
		g_ls.userSetting["opt_speed"]	= $('#settingModal input[name="opt_speed"]:checked').val();
		lsSave(APP_NAME);
	});
}

//------------------------------------------------------------------------------
// ヘルプボタンの設定
//------------------------------------------------------------------------------
function setupHelpButton() {
	// 「ヘルプ」
	$('#cb_help').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		changePage(PAGE_E1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
	});
}


//------------------------------------------------------------------------------
// 確認ダイアログ
//------------------------------------------------------------------------------
function createConfirmDialog() {
	var str = '';
	str += '<div class="modal" id="confirmModal" style="display:none;">';
	str += '<div class="modalBody">';
	str += '<div class="modalMain">';
	str += '	<table>';
	str += '	<tbody>';
	str += '	<tr>';
	str += '		<td id="confirmText" colspan="2"></td>';
	str += '	</tr>';
	str += '	<tr>';
	str += '	</tr>';
	str += '	<tr id="confirmYesNo">';
	str += '		<td><span id="btnYes" class="btn sysBtn">はい</span></td>';
	str += '		<td><span id="btnNo" class="btn sysBtn">いいえ</span></td>';
	str += '	</tr>';
	str += '	<tr id="confirmOK" style="display:none;">';
	str += '		<td colspan="2"><span id="btnOK" class="btn sysBtn">ＯＫ</span></td>';
	str += '	</tr>';
	str += '	<tr id="confirmClose">';
	str += '		<td colspan="2"><span class="btn sysBtn close">閉じる</span></td>';
	str += '	</tr>';
	str += '	</tbody>';
	str += '	</table>';
	str += '</div>';
	str += '</div>';
	str += '</div>';
	$('body').append(str);
}

function showDialog(type, text, fncYes, fncNo) {
	$('#confirmText').html(text);

	$('#btnYes').off('vclick');
	$('#btnNo').off('vclick');
	$('#btnOK').off('vclick');
	
	if (fncYes == null) {
		fncYes	= hideDialog;
	}
	if (fncNo == null) {
		fncNo	= hideDialog;
	}

	if (type == 1) {
		$('#confirmYesNo').show();
		$('#confirmOK').hide();
		$('#confirmClose').hide();

		//$('#btnYes').on('vclick', fncYes);
		//$('#btnNo').on('vclick', fncNo);
		$('#btnYes').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			fncYes(e);
		});
		$('#btnNo').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			fncNo(e);
		});
	} else {
		$('#confirmYesNo').hide();
		$('#confirmOK').show();
		$('#confirmClose').hide();

		//$('#btnOK').on('vclick', fncYes);
		$('#btnOK').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			fncYes(e);
		});
	}
	
	$('#confirmModal').show();
}
function hideDialog() {
	$('#confirmModal').hide();
}


//------------------------------------------------------------------------------
// ボタン効果の設定
//------------------------------------------------------------------------------
function setupButton() {
	var $elm = $('.btn');
	$elm.on('vmousedown', function() {
		$(this).addClass('tch-active');
	});
	$elm.on('vmousemove', function() {
		$('.tch-active').removeClass('tch-active');
	});
	$elm.on('vmouseup', function() {
		$(this).removeClass('tch-active');
	});
}

//------------------------------------------------------------------------------
// 準備完了を待つ
//------------------------------------------------------------------------------
function readyWait() {
	setTimeout(
		function(){
			$('#appCover').hide();
		},
		250
	);
}




