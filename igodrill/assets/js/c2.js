//******************************************************************************
//
// 銀星囲碁ドリル 【C-2】難易度別問題一覧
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
	debug("c2::ready:");

	// アプリの初期化
	initApp(false);
	
	// ドリルヘッダーの設定
	var issueNoStr	= g_ss.selectedIssue;
	var lvStr		= g_ss.selectedLevel + 1;

	issueNoStr	= ('00' + issueNoStr).substr(-2);
	lvStr		= ('00' + lvStr).substr(-2);
	
	$('#drill_header').removeClass();
	$('#drill_header').addClass('vol' + issueNoStr);
	$('#drill_header_lv').removeClass();
	$('#drill_header_lv').addClass('lv' + lvStr);
	$('#drill_header_btn').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		changePage(PAGE_C1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
	});

	// ドリルリストの生成
	createDrillList();

	// 設定ダイアログの生成
	createSettingPage();

	// ボタン効果の設定
	setupButton();

});

function createDrillList() {
/*
	<table id="drill_list">
		<tr>
			<td><span id="drill-01" class="btn"    ><div class="cate cate01"></div><div class="mark clear"></div><span class="no">01</span></span></td>
			<td><span id="drill-02" class="btn"    ><div class="cate cate02"></div><div class="mark failue"></div><span class="no">02</span></span></td>
			<td><span id="drill-03" class="btn"    ><div class="cate cate03"></div><div class="mark complete"></div><span class="no">03</span></span></td>
			<td><span id="drill-04" class="btn new"><div class="cate cate04"></div><div class="mark"></div><span class="no">04</span></span></td>
			<td><span id="drill-05" class="btn new"><div class="cate cate05"></div><div class="mark"></div><span class="no">05</span></span></td>
		</tr>
	</table>
*/
	var str = '';
	//str += '<table id="drill_list">';
	
	var col_max = 5;
	var col_cnt = 0;
	
	for (var i=0; i < mst_drill_list.length; i++) {
		var drill = mst_drill_list[i];
		var playData = '';
		if (g_ls.userPlayData[g_ss.selectedIssue] !== undefined && g_ls.userPlayData[g_ss.selectedIssue][g_ss.selectedLevel] !== undefined) {
			playData = g_ls.userPlayData[g_ss.selectedIssue][g_ss.selectedLevel][i];
		}
		
		if (col_cnt == 0) {
			str += '<tr>';
		}
	
		var no = '0' + (i+1);
		no = no.substring(no.length-2);
		//trace(no);
		
		var noStr		= '0' + (i+1);
		var cateStr		= '0' + drill[Q_IDX_CATEGORY];
		var fstStr		= ' new';
		var markStr		= '';

		noStr	= noStr.substring(noStr.length-2);
		cateStr	= cateStr.substring(cateStr.length-2);
		if (playData != '') {
			fstStr		= '';
			switch(playData) {
				case G_STATE_FAILUE:	markStr	= ' failue';	break;
				case G_STATE_CLEAR:		markStr	= ' clear';		break;
				case G_STATE_COMPLETE:	markStr	= ' complete';	break;
			}
		}

		
		//str += '<td id="drill-' + i + '"><span class="btn"    ><div class="cate cate01"></div><div class="mark clear"></div><span class="no">' + noStr + '</span></span></td>';
		str += '<td id="drill-' + i + '"><span class="btn' + fstStr + '"><div class="cate cate' + cateStr + '"></div><div class="mark' + markStr + '"></div><span class="no">' + noStr + '</span></span></td>';

		col_cnt++;
		if (col_cnt == col_max) {
			str += '</tr>';
			col_cnt = 0;
		}
	}
	//str += '</table>';
	//$('#drill_list').append(str);
	$('#drill_list').html(str);

	$('#drill_list td').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		//g_ss.selectedQuiz	= $(this).attr('id');
		var drill	= $(this).attr('id').replace('drill-', '');
		drill	= parseInt(drill, 10);
		changePage(PAGE_D1, g_ss.selectedIssue, g_ss.selectedLevel, drill);
	});
}

