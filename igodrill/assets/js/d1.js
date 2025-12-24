//******************************************************************************
//
// 銀星囲碁ドリル 【D-１】問題表示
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
	debug("d1::ready:");

	// アプリの初期化
	initApp(false);
	
	// クイズの生成
	createQuiz();

	// 操作ボタンの設定
	// 「問題一覧」ボタン
	$('#cb_back_list').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		changePage(PAGE_C2, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
	});

	// 「前問題」ボタン
	if (g_ss.selectedQuiz <= 0) {
		$('#cb_prev').addClass('disabled');
	} else {
		$('#cb_prev').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			if (g_ss.selectedQuiz > 0) {
				changePage(PAGE_D1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz - 1);
			}
		});
	}

	// 「次問題」ボタン
	if (g_ss.selectedQuiz >= mst_drill_list.length - 1) {
		$('#cb_next').addClass('disabled');
	} else {
		$('#cb_next').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			if (g_ss.selectedQuiz < mst_drill_list.length - 1) {
				changePage(PAGE_D1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz + 1);
			}
		});
	}

	// 「挑戦」ボタン
	$('#cb_play').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		changePage(PAGE_D2, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
	});

	// ボタン効果の設定
	setupButton();
});

