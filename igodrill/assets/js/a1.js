//******************************************************************************
//
// 銀星囲碁ドリル 【A-1】タイトルページ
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
	debug("a1::ready:");

	// アプリの初期化
	initApp(true);

	if (!lsExists(APP_NAME)) {
		lsSave(APP_NAME);
		var elm = $('#introductionModal');
		elm.show();
		elm.find('.close').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			elm.hide();
		});
	}

	// 「最新号」
	$('#top_list_latest').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		changePage(PAGE_C1, mst_latestOpenID, g_ss.selectedLevel, g_ss.selectedQuiz);
	});
	// 「バックナンバー」
	$('#top_list_backnumber').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		changePage(PAGE_B1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
	});
	/*
	// 「シリアル番号発行」
	$('#top_list_serial').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		changePage(PAGE_F1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
	});

	// 「キャンペーン情報」ボタン
	$('#cb_campaign').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		changePage(PAGE_CAMPAIGN, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
	});

	// 「auスマートパスバナー」
	$('#au_smart_pass').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		changePage(PAGE_AU, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
	});
	*/

	// 設定ダイアログの生成
	createSettingPage();
	
	// ヘルプボタンの設定
	setupHelpButton();

	// ボタン効果の設定
	setupButton();

});

