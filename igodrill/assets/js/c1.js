//******************************************************************************
//
// 銀星囲碁ドリル 【C-1】難易度選択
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
	debug("c1::ready:");

	// アプリの初期化
	initApp(false);

	// レベルヘッダーの設定
	var issueNoStr	= g_ss.selectedIssue;
	issueNoStr	= ('00' + issueNoStr).substr(-2);
	$('#level_header').removeClass();
	$('#level_header').addClass('vol' + issueNoStr);
	if (g_ss.selectedIssue == mst_latestOpenID) {
		// 最新号選択の場合は、トップページへ戻る
		$('#level_header_btn').addClass('toTop');
	}
	// 「戻る」
	$('#level_header_btn').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		if (g_ss.selectedIssue == mst_latestOpenID) {
			changePage(PAGE_A1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
		} else {
			changePage(PAGE_B1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
		}
	});

	// レベルリストの生成
	createLevelList();

	// レベルリストの設定
	$('.level_list_lv').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		var lv	= $(this).attr('id').replace('level_list_lv-', '');
		lv	= parseInt(lv, 10);
		changePage(PAGE_C2, g_ss.selectedIssue, lv - 1, g_ss.selectedQuiz);
	});
	
	// 解答状況の設定
	createIssueState();

	// 設定ダイアログの生成
	createSettingPage();

	// 確認ダイアログの生成
	createConfirmDialog();
	
	// 「記録消去」ボタン
	$('#cb_issue_clear').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		var issueNoStr	= g_ss.selectedIssue;
		issueNoStr	= parseInt(issueNoStr.substr(-2), 10);
		var text = issueNoStr + '月号の解答記録を消去します。<br>よろしいですか？<br>（この処理は元に戻せません）<br>';
		showDialog(1, text, function(){
			deleteSaveData(g_ss.selectedIssue);	// セーブデータ削除
			lsSave(APP_NAME);
			unsetIssueState();
			createIssueState();
			
			text = issueNoStr + '月号の解答記録を消去しました。';
			showDialog(0, text, null, null);
		}, null);
	});

	// ボタン効果の設定
	setupButton();
});

function createLevelList() {
/*
	<table id="level_list">
		<tr>
			<td><span id="level_list_lv-06" class="btn"></span></td>
			<td><span id="level_list_lv-05" class="btn"></span></td>
		</tr>
		<tr>
			<td><span id="level_list_lv-04" class="btn"></span></td>
			<td><span id="level_list_lv-03" class="btn"></span></td>
		</tr>
		<tr>
			<td><span id="level_list_lv-02" class="btn"></span></td>
			<td><span id="level_list_lv-01" class="btn"></span></td>
		</tr>
	</table>
*/
	for (var i=0; i < 6; i++) {
		if (i >= mst_level_list.length) {
			var lv = ('0' + (i+1)).substr(-2);
			$('#level_list_lv-' + lv).hide();
		}
	}

}

function unsetIssueState() {
	$('#issue_status_clear').hide();
	$('#issue_status_comp').hide();
	$('#issue_status_text').hide();
	$('#issue_status_comp_text').hide();
	$('#issue_status_comp_text_lv').hide();
	$('#issue_status').removeClass();
	$('#issue_status_clear').removeClass();
	$('#issue_status_comp').removeClass();
	$('#issue_status_text').removeClass();
}

function createIssueState() {

	// デバッグ値を設定
	//debug_createIssueState();


	var issueNoStr	= g_ss.selectedIssue;
	issueNoStr	= ('00' + issueNoStr).substr(-2);
	$('#issue_status').addClass('vol' + issueNoStr);
	$('#issue_status_clear').addClass('vol' + issueNoStr);
	$('#issue_status_comp').addClass('vol' + issueNoStr);
	$('#issue_status_text').addClass('vol' + issueNoStr);

	var all_clear_list		= [];
	var all_complete_list	= [];
	if (g_ls.userPlayData[g_ss.selectedIssue] !== undefined) {
		for (var i=0; i < g_ls.userPlayData[g_ss.selectedIssue].length; i++) {
			all_clear_list[i]		= true;
			all_complete_list[i]	= true;
			for (var j=0; j < g_ls.userPlayData[g_ss.selectedIssue][i].length; j++) {
				if (g_ls.userPlayData[g_ss.selectedIssue][i][j] < G_STATE_CLEAR) {
					all_clear_list[i]		= false;
					all_complete_list[i]	= false;
					//break;
				}
				if (g_ls.userPlayData[g_ss.selectedIssue][i][j] < G_STATE_COMPLETE) {
					all_complete_list[i]	= false;
				}
			}
			if (all_clear_list[i] == false) {
				all_complete_list[i]	= false;
			}
		}
	}
	

	
	var real_clear_state		= 0;	// 1:制覇、2:完全制覇、3:全問制覇、4:全問完全制覇
	var real_all_clear_fg		= true;
	var real_all_clear_lv		= 0;
	var real_all_complete_fg	= true;
	var real_all_complete_lv	= 0;

	// クリアしている最高難易度をチェック
	if (all_clear_list.length > 0) {
		for (var j=0; j < all_clear_list.length ; j++) {
			if (all_clear_list[j] == true) {
				real_all_clear_lv = j+1;
			} else {
				real_all_clear_fg = false;
			}
		}
	} else {
		real_all_clear_fg = false;
	}
	if (all_complete_list.length > 0) {
		for (var j=0; j < all_complete_list.length ; j++) {
			if (all_complete_list[j] == true) {
				real_all_complete_lv = j+1;
			} else {
				real_all_complete_fg = false;
			}
		}
	} else {
		real_all_complete_fg = false;
	}

	
	if (real_all_complete_fg) {
		// 「全問完全制覇」
		real_clear_state = 4;
	} else if (real_all_clear_fg) {
		// 「全問制覇」
		real_clear_state = 3;
	} else if (real_all_clear_lv > 0 || real_all_complete_lv > 0) {
		// 「制覇」か「完全制覇」は、難易度が高い方を採用
		if (real_all_clear_lv > real_all_complete_lv) {
			real_clear_state = 1;
		} else {
			real_clear_state = 2;
		}
	}


	if (real_clear_state > 0) {
		$('#issue_status_clear').show();

		if (real_clear_state == 4) {
			$('#issue_status_comp').show();
		}
		if (real_clear_state == 1 || real_clear_state == 2) {
			if (real_all_clear_lv > 0) {
				$('#issue_status_comp_text_lv').addClass('lv' + ('00' + real_all_clear_lv).substr(-2));
				$('#issue_status_comp_text_lv').show();
			}
		}
		$('#issue_status_comp_text').addClass('state' + ('00' + real_clear_state).substr(-2));
		$('#issue_status_comp_text').show();
	} else {
		$('#issue_status_text').show();
	}


}

function debug_createIssueState() {
	// デバッグ値を設定
	
	// 初期化
	var ary_level = [0,1,2,3,4,5];
	var cl_state = G_STATE_NONE;	// G_STATE_FAILUE	G_STATE_CLEAR	G_STATE_CLEAR
	debugC1Set(ary_level, cl_state)

	// 全問正解の難易度を設定
	ary_level = [
		//0,
		1,
		//2,
		//3,
		//4,
		//5
	];
	cl_state = G_STATE_CLEAR;
	debugC1Set(ary_level, cl_state)

	// 全問完全正解の難易度を設定
	ary_level = [
		0,
		//1,
		//2,
		//3,
		//4,
		//5
	];
	cl_state = G_STATE_COMPLETE;
	debugC1Set(ary_level, cl_state)

	function debugC1Set(ary_level, cl_state) {
		for (var i=0; i < 6; i++) {
			if (!in_array(i, ary_level)) continue;

			for (var j=0; j < 30; j++) {
				g_ls.userPlayData[g_ss.selectedIssue][i][j] = cl_state;
			}
		}
	}

	function in_array(n, ary) {
		for(var k = 0; k < ary.length; k++) {
			if (ary[k] == n) {
				return true;
			}
		}
		return false;
	}
}

