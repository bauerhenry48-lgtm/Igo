//******************************************************************************
//
// 銀星囲碁ドリル ゲーム/【D-2】問題
// 
// 最終更新日: 2015/05/12
//
//******************************************************************************

function debug(str) {
	console.log(str);
}

//==============================================================================
// ロード時読み込み
//==============================================================================
$(function() {
	debug("game::ready:");
	
	// アプリの初期化
	initApp(false);

	// ゲームの初期化
	initGame();

	// 設定画面の生成
	createSettingPage();

	// 確認ダイアログの生成
	createConfirmDialog();

	// ヘルプボタンの設定
	setupHelpButton();

	// ボタン効果の設定
	setupButton();


	// ゲームの開始
	startGame();

});







// ゲームモード
var GAME_MODE_MANUAL	= 1;
var GAME_MODE_AUTO		= 2;
var GAME_MODE_TRIAL		= 3;

// クリア状態
var ROUTE_CHK_STATE_CONTINUE		= 1;	// 継続
var ROUTE_CHK_STATE_END_CONTINUE	= 2;	// ルート無し不正解
var ROUTE_CHK_STATE_END_NG			= 3;	// ルート有り不正解
var ROUTE_CHK_STATE_END_OK			= 4;	// 正解

var g_giveup			= false;
var g_mode				= GAME_MODE_MANUAL;
var g_turn				= 0;
var g_target			= 1;					// 1:自分、-1:相手
var g_nowRoute			= [];
var g_history			= [];
var g_firstBoard		= null;
var g_trialBoard		= null;
var g_keepBoard			= null;
var g_keepHistory		= null;
var g_keepTurn			= null;
var g_jo_targetCell		= null;

var g_jo_cursor			= null;
var g_cursorX			= 0;
var g_cursorY			= 0;


//------------------------------------------------------------------------------
// ゲームの初期化
//------------------------------------------------------------------------------
function initGame() {
	// クイズの作成
	createQuiz();
	// ゲーム開始時の盤面を記憶
	g_firstBoard = getBoardState();

	// 対象セルの設定
	setupTargetCell();

	// クイズのルート番号の作成
	// 解答特定の為の問題番号
	for (var i=0; i < g_question[Q_IDX_ROUTE].length; i++) {
		g_question[Q_IDX_ROUTE][i][Q_R_IDX_NO]	= i;
	}
	
	//カーソルの生成
	createCursor();
}

//------------------------------------------------------------------------------
// ゲームの開始
//------------------------------------------------------------------------------
function startGame() {
	g_mode		= GAME_MODE_MANUAL;
	g_turn		= 0;
	g_target	= 1;
	g_nowRoute	= g_question[Q_IDX_ROUTE];

	g_cursorX = parseInt(g_maxXY/2, 10);
	g_cursorY = parseInt(g_maxXY/2, 10);

	setCursor();
	$('#cb_setting_end').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		enableGameControl(false);
		acceptUserAction();

		setCursor();
	});

	beginTurn();
}

//------------------------------------------------------------------------------
// ゲームのリセット
//------------------------------------------------------------------------------
function resetGame() {
	// ゲーム開始時の盤面を復元
	restoreBoard(g_firstBoard);

	g_turn		= 0;
	g_target	= 1;
	g_nowRoute	= g_question[Q_IDX_ROUTE];

	chechHistory();
	setQuizHeaderTurn(g_color[g_target], g_turn);
	beginTurn();
}

//------------------------------------------------------------------------------
// ゲームのギブアップ
//------------------------------------------------------------------------------
function giveupGame() {
	enableGameControl(false);

	// ○×表示前にはカーソルは消す
	g_jo_cursor.hide();

	g_giveup	= true;
	g_mode		= GAME_MODE_AUTO;

	// ゲーム開始時の盤面を復元
	restoreBoard(g_firstBoard);


	g_turn		= 0;
	g_target	= 1;
	g_nowRoute	= [];

	if (g_question[Q_IDX_CATEGORY] == Q_CATE_SELECTION) {
		g_nowRoute.push(g_question[Q_IDX_ROUTE][g_question[Q_IDX_ANSWER_NO]]);
	} else {
		g_nowRoute.push(g_question[Q_IDX_ROUTE][0]);
	}
	trace('giveupGame');
	trace(g_nowRoute[0]);
	beginTurn();
}

//------------------------------------------------------------------------------
// 検討開始
//------------------------------------------------------------------------------
function startTrial() {
	trace('startTrial');
	enableGameControl(false);
	g_mode			= GAME_MODE_TRIAL;
	
	// 検討前の盤面を記憶
	g_keepBoard		= getBoardState();
	g_keepHistory	= g_history;
	g_keepTurn		= g_turn;

	// 現在の盤面は置き石に
	$('.cell').children('.stone').each(function(){
		$(this).text('');
		$(this).removeClass('mark');
	});
	// 検討開始時の盤面を記憶
	g_trialBoard	= getBoardState();
	// 対象セルの設定
	setupTargetCell();

	g_history		= [];
	g_turn			= 0;

	$('#cb_trial').hide();
	$('#cb_giveup').hide();
	$('#cb_back_detail').hide();
	$('#cb_menu').hide();

	$('#cb_trial_end').show();
	$('#trial_text').show();

	chechHistory();
	setQuizHeaderTurn(g_color[g_target], g_turn);
	beginTurn();
	trace('startTrial 2');
}

//------------------------------------------------------------------------------
// 検討終了
//------------------------------------------------------------------------------
function endTrial() {
	trace('endTrial');
	enableGameControl(false);
	//trace(g_history);
	//trace(g_keepHistory);
	g_mode			= GAME_MODE_MANUAL;

	// 検討前の盤面を復元
	restoreBoard(g_keepBoard);
	// 対象セルの設定
	setupTargetCell();

	g_history		= g_keepHistory;
	g_turn			= g_keepTurn;
	g_target		= 1;
	recheckRoute();

	$('#cb_trial_end').hide();
	$('#trial_text').hide();

	$('#cb_trial').show();
	$('#cb_giveup').show();
	$('#cb_back_detail').show();
	$('#cb_menu').show();

	chechHistory();
	setQuizHeaderTurn(g_color[g_target], g_turn);
	beginTurn();
	trace('endTrial 2');
}

//------------------------------------------------------------------------------
// 検討リセット
//------------------------------------------------------------------------------
function resetTrial() {
	// 検討開始時の盤面を復元
	restoreBoard(g_trialBoard);
	
	g_history		= [];
	g_turn			= 0;
	g_target		= 1;
	recheckRoute();

	chechHistory();
	setQuizHeaderTurn(g_color[g_target], g_turn);
	beginTurn();
}




//------------------------------------------------------------------------------
// ターンの開始
//------------------------------------------------------------------------------
function beginTurn() {
	trace('beginTurn');
	trace(g_nowRoute);
	if (g_target == 1) {trace('自分');}else{trace('相手');}

	var route = g_nowRoute[0];
	
	if (g_mode == GAME_MODE_MANUAL) {
		if (g_target == 1) {		// 自分の番
			// ユーザー操作を受付
			acceptUserAction();
		} else {					// 相手の番
			// 自動実行
			execRoute(route, g_turn, g_target);
		}
	} else if (g_mode == GAME_MODE_AUTO) {
		// 自動実行
		execRoute(route, g_turn, g_target);
	} else if (g_mode == GAME_MODE_TRIAL) {
		// ユーザー操作を受付
		acceptUserAction();
	}
}

//------------------------------------------------------------------------------
// ユーザー操作の受付
//------------------------------------------------------------------------------
function acceptUserAction() {
	enableGameControl(true);
	if (g_ls.userSetting.opt_control == 1) {
		enableCursor(true);
	} else {
		g_jo_targetCell.on('vclick', function (e) {
			e.stopPropagation();e.preventDefault();
			if (g_ls.userSetting.opt_control == 1) return;

			// 既に石があったら置かない
			if (existStoneToObj($(this))) return false;

			var pos		= $(this).attr('id').replace('cell-', '');

			// 禁じ手なら置けない
			if (chechStoneTaboo(pos, g_color[g_target])) return false;

			enableGameControl(false);
			
			// ターンを実行
			//execTurn($(this), g_turn, g_target);
			execTurn(pos, g_turn, g_target);
		});
	}
}

//------------------------------------------------------------------------------
// ルートの自動実行
//------------------------------------------------------------------------------
function execRoute(route, turn, target) {
	var turnTimer = setTimeout(
		function(){
			// ターンを実行
			execTurn(route[Q_R_IDX_PATH][turn], turn, target);
		},
		g_opt_speed[g_ls.userSetting["opt_speed"]]
	);
}

//------------------------------------------------------------------------------
// ターンの処理
//------------------------------------------------------------------------------
function procTurn() {
	g_turn++;
	g_target = g_target * -1;
	
	chechHistory();
	setQuizHeaderTurn(g_color[g_target], g_turn);
	beginTurn();
}

//------------------------------------------------------------------------------
// ターンの実行
//------------------------------------------------------------------------------
function execTurn(pos, turn, target) {

//trace('execTurn(' + pos + ',' + turn + ',' + target + ')');
	if (g_mode != GAME_MODE_TRIAL) {
		var ret			= checkRoute(g_nowRoute, g_turn, pos);
		var state		= ret['state'];
		var nextRoute	= ret['nextRoute'];
//trace(nextRoute);
		if (state == ROUTE_CHK_STATE_END_CONTINUE) {
			// ルート無し不正解
			// ×表示
			dispMiss(function(){
				acceptUserAction();
			});
		}
		else {
			// 候補ルートを更新
			g_nowRoute		= nextRoute;

			// 石を置く
			execStone(pos, g_turn, g_target);
			
			if (state == ROUTE_CHK_STATE_END_OK || state == ROUTE_CHK_STATE_END_NG) {
				// 成功か失敗
				saveClear(state);
			}

			if (turn == 0 && g_question[Q_IDX_CATEGORY] == Q_CATE_SELECTION && g_mode != GAME_MODE_TRIAL && !g_giveup) {
				// 選択問題の初回の場合

				// ○×表示前にはカーソルは消す
				g_jo_cursor.hide();

				var _execTurn = function() {
					if (state == ROUTE_CHK_STATE_CONTINUE) {
						procTurn();
					} else {
						dispClearMessage();
					}
				};

				// 選択問題（布石）の場合は、初手以降は自動実行
				g_mode = GAME_MODE_AUTO;

				var route = g_nowRoute[0];
				if (route[Q_R_IDX_NO] == g_question[Q_IDX_ANSWER_NO]) {
					// ○表示
					dispSuccess(function(){
						_execTurn();
					});
				} else {
					// ×表示
					dispFailue(function(){
						_execTurn();
					});
				}
			}
			//else if (state == ROUTE_CHK_STATE_END_OK || state == ROUTE_CHK_STATE_END_NG) {
			else if (state != ROUTE_CHK_STATE_CONTINUE) {
				// 継続以外の場合
				// 成功か失敗

				// ○×表示前にはカーソルは消す
				g_jo_cursor.hide();
				
				if (g_question[Q_IDX_CATEGORY] == Q_CATE_SELECTION) {
					dispClearMessage();
				} else {
					if (!g_giveup) {
						if (state == ROUTE_CHK_STATE_END_OK) {
							// ○表示
							dispSuccess(function(){
								dispClearMessage();
							});
						} else {
							// ×表示
							dispFailue(function(){
								dispClearMessage();
							});
						}
					} else {
						dispClearMessage();
					}
				}
			}
			//else if (state == ROUTE_CHK_STATE_CONTINUE) {
			else {
				procTurn();
			}
		}
	} else {

		// 石を置く
		execStone(pos, g_turn, g_target);

		procTurn();
	}
}


//------------------------------------------------------------------------------
// 石を置く
//------------------------------------------------------------------------------
function execStone(pos, turn, target) {
	var color = g_color[target];
	var jo = $('#cell-' + pos);

	var oldStone	= '';	// 置く前の石
	var addStone	= '';	// 今回の石
	var dellStones	= [];	// 今回取った石

	// 置く前の石を記憶
//trace('execTurn('+turn+')');
//trace(jo);
	oldStone	= getStoneStateToObj(jo);

	// 石を置く
	putStoneToObj(jo, color);
	setNumberToObj(jo, turn+1);
	addStone	= getStoneStateToObj(jo);
	
	// 囲まれた石を取る
	dellStones = chechStoneRemove(color);
	
	// 履歴に追加
	addHistory(turn, oldStone, addStone, dellStones);
}

//------------------------------------------------------------------------------
// セーブする
//------------------------------------------------------------------------------
function saveClear(state) {
	// クリア状態をセーブ
	if (g_ls.userPlayData[g_ss.selectedIssue] === undefined) {
		initializeSaveData(g_ss.selectedIssue);	// セーブデータが存在しない場合は作成
	}
	var clear_state = G_STATE_NONE;
	if (state == ROUTE_CHK_STATE_END_OK && !g_giveup) {
	//if (state == ROUTE_CHK_STATE_END_OK) {
		if (g_ls.userPlayData[g_ss.selectedIssue][g_ss.selectedLevel][g_ss.selectedQuiz] == G_STATE_NONE) {
			clear_state = G_STATE_COMPLETE;
		} else {
			clear_state = G_STATE_CLEAR;
		}
	} else {
		clear_state = G_STATE_FAILUE;
	}
	if (g_ls.userPlayData[g_ss.selectedIssue][g_ss.selectedLevel][g_ss.selectedQuiz] < clear_state) {
		g_ls.userPlayData[g_ss.selectedIssue][g_ss.selectedLevel][g_ss.selectedQuiz] = clear_state;
		lsSave(APP_NAME);
	}
}

//------------------------------------------------------------------------------
// 盤面データ取得
//------------------------------------------------------------------------------
function getBoardState() {
	var ret = [];

	var blackStone	= [];
	var whiteStone	= [];
	var noneStone	= [];

	for (var y = 0; y < g_maxXY; y++) {
		for (var x = 0; x < g_maxXY; x++) {
			var jo		= $('#cell-' + ('00' + ((y+g_ofsY) * 20 + (x+g_ofsX))).substr(-3));
			var stone	= getStoneStateToObj(jo);
			if (jo.children('.stone').hasClass('stoneB')) {
				blackStone.push(stone);
			} else if (jo.children('.stone').hasClass('stoneW')) {
				whiteStone.push(stone);
			} else if (jo.children('.stone').hasClass('mark')) {
				noneStone.push(stone);
			}
		}
	}
	
	ret.push(blackStone);
	ret.push(whiteStone);
	ret.push(noneStone);
	
	return ret;
}

//------------------------------------------------------------------------------
// 盤面復元
//------------------------------------------------------------------------------
function restoreBoard(boardData) {

	for (var y = 0; y < g_maxXY; y++) {
		for (var x = 0; x < g_maxXY; x++) {
			var jo		= $('#cell-' + ('00' + ((y+g_ofsY) * 20 + (x+g_ofsX))).substr(-3));
			clearStoneToObj(jo);
		}
	}

	var blackStone	= boardData[0];
	var whiteStone	= boardData[1];
	var noneStone	= boardData[2];

	for (var i=0; i < blackStone.length; i++) {
		putStone(blackStone[i][H_FMT_POS], 'B');
		if (blackStone[i][H_FMT_NO] != '') {
			setNumber(blackStone[i][H_FMT_POS], blackStone[i][H_FMT_NO]);
		} else if (blackStone[i][H_FMT_MARK] != '') {
			setMark(blackStone[i][H_FMT_POS], blackStone[i][H_FMT_MARK]);
		}
	}

	for (var i=0; i < whiteStone.length; i++) {
		putStone(whiteStone[i][H_FMT_POS], 'W');
		if (whiteStone[i][H_FMT_NO] != '') {
			setNumber(whiteStone[i][H_FMT_POS], whiteStone[i][H_FMT_NO]);
		} else if (whiteStone[i][H_FMT_MARK] != '') {
			setMark(whiteStone[i][H_FMT_POS], whiteStone[i][H_FMT_MARK]);
		}
	}

	for (var i=0; i < noneStone.length; i++) {
		if (noneStone[i][H_FMT_MARK] != '') {
			setMark(noneStone[i][H_FMT_POS], noneStone[i][H_FMT_MARK]);
		}
	}
}







//------------------------------------------------------------------------------
// ○の表示
//------------------------------------------------------------------------------
function dispSuccess(callback) {
	trace('dispSuccess');
	var joEffectBox;
	joEffectBox = $('#effectSuccess');
	joEffectBox.off('webkitAnimationEnd animationend');
	//joEffectBox.css('display', 'block');
	joEffectBox.addClass('effect-success');
	joEffectBox.show();

	joEffectBox.on('webkitAnimationEnd animationend',function(){
		joEffectBox.hide();
		joEffectBox.removeClass('effect-success effect-failue effect-miss');
		
		callback();
	});
}
//------------------------------------------------------------------------------
// ×の表示
//------------------------------------------------------------------------------
function dispFailue(callback) {
	trace('dispFailue');
	var joEffectBox;
	joEffectBox = $('#effectFailue');
	joEffectBox.off('webkitAnimationEnd animationend');
	joEffectBox.addClass('effect-failue');
	joEffectBox.show();

	joEffectBox.on('webkitAnimationEnd animationend',function(){
		joEffectBox.hide();
		joEffectBox.removeClass('effect-success effect-failue effect-miss');
		
		callback();
	});
}
//------------------------------------------------------------------------------
// ×の表示
//------------------------------------------------------------------------------
function dispMiss(callback) {
	trace('dispMiss');
	var joEffectBox;
	joEffectBox = $('#effectFailue');
	joEffectBox.off('webkitAnimationEnd animationend');
	joEffectBox.addClass('effect-miss');
	joEffectBox.show();

	joEffectBox.on('webkitAnimationEnd animationend',function(){
		joEffectBox.hide();
		joEffectBox.removeClass('effect-success effect-failue effect-miss');
		
		callback();
	});
}
//------------------------------------------------------------------------------
// クリアメッセージの表示
//------------------------------------------------------------------------------
function dispClearMessage() {
	// メッセージ表示
	if (g_nowRoute.length > 0) {
		var route = g_nowRoute[0];
		$('#quiz_text_window_text').html(route[Q_R_IDX_DETAIL].replace(/@@/g,'<br>'));

		for (var i=0; i < route[Q_R_IDX_MARK].length; i++) {
			var tmp = route[Q_R_IDX_MARK][i].split(',');
			if (tmp.length < 2) continue;
			setMark(tmp[1], tmp[0]);
		}

	} else {
		$('#quiz_text_window_text').html('残念でした。');
	}

	var elm = $('#quiz_text_window');
	elm.show();
	$('#gameCover').hide();
	elm.find('.close').on('vclick', function(e){
		e.stopPropagation();e.preventDefault();
		// 問題選択へ戻る
		changePage(PAGE_D1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
	});
}


//------------------------------------------------------------------------------
// ルートの再チェック
//------------------------------------------------------------------------------
function recheckRoute() {
	g_nowRoute = g_question[Q_IDX_ROUTE];
	for (var i=0; i < g_turn; i++) {
		var ret			= checkRoute(g_nowRoute, i, getHistory(i));
		var nextRoute	= ret['nextRoute'];
		g_nowRoute		= nextRoute;
	}
}

//------------------------------------------------------------------------------
// ルートのチェック
//------------------------------------------------------------------------------
function checkRoute(nowRoute, turn, pos) {
	var state		= ROUTE_CHK_STATE_CONTINUE;	// ルートが有る＝続行
	var nextRoute	= [];
	var is_correct	= false;

	for (var i=0; i < nowRoute.length; i++) {
		var route = nowRoute[i];
		if (route[Q_R_IDX_PATH].length-1 < turn) continue;
		
		if (route[Q_R_IDX_PATH][turn] == pos) {
			nextRoute.push(route);

			if (route[Q_R_IDX_PATH].length-1 == turn) {
				if (g_question[Q_IDX_CATEGORY] == Q_CATE_SELECTION) {
					if (route[Q_R_IDX_NO] == g_question[Q_IDX_ANSWER_NO]) {
						// 純正解
						trace('純正解');
						state	= ROUTE_CHK_STATE_END_OK;
						break;
					} else {
						// ルート有りの不正解
						state	= ROUTE_CHK_STATE_END_NG;
						break;
					}
				} else {
					if (route[Q_R_IDX_NO] == 0) {
						// 純正解
						trace('純正解');
						state	= ROUTE_CHK_STATE_END_OK;
						break;
					} else if (route[Q_R_IDX_PATH].length % 2 != 0 && route[Q_R_IDX_ODD] === false) {
						// ユーザーの手で終了する正解
						trace('ユーザーの手で終了する正解');
						state	= ROUTE_CHK_STATE_END_OK;
						break;
					} else if (route[Q_R_IDX_PATH].length % 2 == 0 && route[Q_R_IDX_ODD] === true) {
						// ＰＣの手で終了する正解
						trace('ＰＣの手で終了する正解');
						state	= ROUTE_CHK_STATE_END_OK;
						break;
					} else {
						// ルート有りの不正解
						trace('ルート有りの不正解');
						state	= ROUTE_CHK_STATE_END_NG;
						break;
					}
				}
			}
		}
	}

	if (state != ROUTE_CHK_STATE_CONTINUE) {
		// ルートが有る＝続行以外
		trace(nextRoute);
		nextRoute	= nextRoute.slice(nextRoute[nextRoute.length-1], 1);
	}
	trace(state);

	if (nextRoute.length < 1) {
		// ルート無しの不正解
		trace('ルート無しの不正解');
		state	= ROUTE_CHK_STATE_END_CONTINUE;
	}
	
	var ret = {
		"state"		: state,
		"nextRoute"	: nextRoute
	};
	
	return ret;
}

//------------------------------------------------------------------------------
// 履歴
//------------------------------------------------------------------------------
var H_OLD_STONE = 0;
var H_ADD_STONE = 1;
var H_DEL_STONE = 2;

var H_FMT_POS	= 0;
var H_FMT_MARK	= 1;
var H_FMT_NO	= 2;

/*
var g_history = [];
[
	// １ターン目
	[
		// 置く前の石
		[
			座標,
			マーク,
			数字
		],
		// 今回置いた石
		[],
		// 今回取られた石
		[]
	]
]
*/

//------------------------------------------------------------------------------
// 履歴の追加
//------------------------------------------------------------------------------
function addHistory(turn, oldStone, addStone, dellStones) {
	var a_history = new Array();
	a_history.push(oldStone);
	a_history.push(addStone);
	for (var i=0; i < dellStones.length; i++) {
		a_history.push(dellStones[i]);
		//trace('dellStones[i]=' + dellStones[i]);
	}
	
	if (g_history.length > turn) {
		g_history = g_history.slice(0, turn);
	}
	g_history[turn] = a_history;

trace('addHistory');
trace('現在のターン' + g_turn + ' 今回のターン' + turn);
trace('今回の履歴数' + a_history.length);
trace(a_history);
trace('現在の履歴数' + g_history.length);
trace(g_history);

}

//------------------------------------------------------------------------------
// 履歴座標データの取得
//------------------------------------------------------------------------------
function getHistory(turn) {
trace(turn);
trace(g_history);
	return g_history[turn][H_ADD_STONE][H_FMT_POS];
}


//------------------------------------------------------------------------------
// 履歴のアンドゥ
//------------------------------------------------------------------------------
function undoHistory() {
	trace('undoHistory ' + g_turn);
	trace(g_history);
	if (doHistory(g_turn-1, false)) {
		trace('１回目の履歴に成功');
		g_turn--;
		g_target = g_target * -1;
	} else {
		trace('１回目の履歴に失敗');
	}
	if (g_mode != GAME_MODE_TRIAL) {
		if (doHistory(g_turn-1, false)) {
			trace('２回目の履歴に成功');
			g_turn--;
			g_target = g_target * -1;
		} else {
			trace('２回目の履歴に失敗');
		}
	}
	trace('undoHistory ' + g_turn);

	chechHistory();
	setQuizHeaderTurn(g_color[g_target], g_turn);
	recheckRoute();
}
//------------------------------------------------------------------------------
// 履歴のリドゥ
//------------------------------------------------------------------------------
function redoHistory() {
	trace(g_history);
	trace('redoHistory ' + g_turn);
	if (doHistory(g_turn, true)) {
		trace('１回目の履歴に成功');
		g_turn++;
		g_target = g_target * -1;
	} else {
		trace('１回目の履歴に失敗');
	}
	if (g_mode != GAME_MODE_TRIAL) {
		if (doHistory(g_turn, true)) {
			trace('２回目の履歴に成功');
			g_turn++;
			g_target = g_target * -1;
		} else {
			trace('２回目の履歴に失敗');
		}
	}
	trace('redoHistory ' + g_turn);

	chechHistory();
	setQuizHeaderTurn(g_color[g_target], g_turn);
	recheckRoute();
}
//------------------------------------------------------------------------------
// 履歴の実行
//------------------------------------------------------------------------------
function doHistory(turn, fg) {
	if (turn < 0 || turn > g_history.length-1) {
		trace('履歴失敗範囲外' + turn + ':' + g_history.length);
		return false;
	}
	var a_history = g_history[turn];
	if (a_history.length < 1) {
		trace('履歴失敗範囲外2');
		return false;
	}

trace('doHistory');
trace('現在のターン' + g_turn + ' 今回のターン' + turn);
trace('今回の履歴数' + a_history.length);
trace(a_history);
trace('現在の履歴数' + g_history.length);
trace(g_history);

	var oldStone = a_history[H_OLD_STONE];
	var addStone = a_history[H_ADD_STONE];
	var delStones = [];
	if (a_history.length >= H_DEL_STONE) {
		delStones = a_history.slice(H_DEL_STONE);
	}

	var target1	= (turn % 2 == 0)?1:-1;
	var target2	= (turn % 2 == 0)?-1:1;
	var color1	= g_color[target1];
	var color2	= g_color[target2];

	if (fg) {
		// 実行の場合

		// 置く前の石は、置くことで上書きされて消えてしまう。

		// 石を置く
		putStone(addStone[H_FMT_POS], color1);
		setNumber(addStone[H_FMT_POS], addStone[H_FMT_NO]);
		
		// 囲まれた石を取る
		for (var i=0; i < delStones.length; i++) {
			clearStone(delStones[i][H_FMT_POS]);
		}

	} else {
		// 実行取り消しの場合
		
		// 取られた石を戻す
		for (var i=0; i < delStones.length; i++) {
			putStone(delStones[i][H_FMT_POS], color2);
			setNumber(delStones[i][H_FMT_POS], delStones[i][H_FMT_NO]);
		}

		// 置いた石を戻す
		clearStone(addStone[H_FMT_POS]);
		
		// 石を置く前に戻す
		setMark(oldStone[H_FMT_POS], oldStone[H_FMT_MARK]);
	}
	
	return true;
}

//------------------------------------------------------------------------------
// 履歴ボタンのチェック
//------------------------------------------------------------------------------
function chechHistory() {
	trace('chechHistory');
	trace(g_turn);
	trace(g_history.length);
	trace(g_history);
	$('#cb_undo').off('vclick');

	if (g_mode == GAME_MODE_AUTO) {
		$('#cb_undo').addClass('disabled');
	} else {
		if (g_turn < 1) {
			$('#cb_undo').addClass('disabled');
		} else {
			$('#cb_undo').removeClass('disabled');
			$('#cb_undo').on('vclick', function(e){
				e.stopPropagation();e.preventDefault();
				$('#cb_undo').off('vclick');

				if (g_mode == GAME_MODE_MANUAL && g_target == -1 ) {
					trace('相手中');
					return;
				}
				trace('一手戻る');
				undoHistory();
			});
		}
	}
}




//------------------------------------------------------------------------------
// 対象セルの設定
//------------------------------------------------------------------------------
function setupTargetCell() {
	if (g_jo_targetCell != null) {
		g_jo_targetCell.off('vclick');
	}
	
	// 対象セルの設定
	if (g_question[Q_IDX_CATEGORY] == Q_CATE_SELECTION && g_mode != GAME_MODE_TRIAL) {
		// 選択問題の場合
		var selections = [];
		for (var i=0; i < g_question[Q_IDX_FIRST_MARK].length; i++) {
			var tmp = g_question[Q_IDX_FIRST_MARK][i].split(',');
			if (tmp.length < 2) continue;
			selections.push('#cell-' + tmp[1]);
		}
		selectionStr = selections.join(',');
		g_jo_targetCell = $(selectionStr);

	} else {
		// 入力問題の場合
		g_jo_targetCell = $('.cell');
	}
}

//------------------------------------------------------------------------------
// ゲームコントロールの有効化
//------------------------------------------------------------------------------
function enableGameControl(fg) {
	if (fg) {
		$('#gameCover').hide();

		// 「一手戻る」
		chechHistory();

		// 「もう一度」
		$('#cb_reset').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			trace('もう１一度');
			if (g_mode == GAME_MODE_TRIAL) {
				resetTrial();
			} else {
				resetGame();
			}
		});

		// 「解答」
		$('#cb_giveup').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			trace('解答');
			var text = '解答を表示しますか？';
			showDialog(1, text, function(){
				hideDialog();
				giveupGame();
			}, null);

		});
		// 「問題」
		$('#cb_back_detail').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			trace('問題');
			var text = '問題表示に戻りますか？';
			showDialog(1, text, function(){
				changePage(PAGE_D1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
			}, null);
		});

		// 「検討」
		$('#cb_trial').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			trace('検討');
			startTrial();
		});
		// 「検討終わり」
		$('#cb_trial_end').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			trace('検討終わり');
			endTrial();
		});

		// 「メニュー」
		var elm = $('#menuModal');
		$('#cb_menu').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			trace('メニュー');
			elm.show();
		});
		elm.find('.close').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			elm.hide();
		});
		// 「トップページ」
		$('#cb_back_top').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			var text = 'トップページへ戻りますか？';
			showDialog(1, text, function(){
				changePage(PAGE_A1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
			}, null);
		});
		// 「難易度選択」
		$('#cb_back_level').on('vclick', function(e){
			e.stopPropagation();e.preventDefault();
			var text = '難易度選択へ戻りますか？';
			showDialog(1, text, function(){
				changePage(PAGE_C1, g_ss.selectedIssue, g_ss.selectedLevel, g_ss.selectedQuiz);
			}, null);
		});
	} else {
		$('#gameCover').show();

		g_jo_targetCell.off('vclick');
		enableCursor(false);

		$('#cb_undo').off('vclick');
		$('#cb_reset').off('vclick');
		$('#cb_giveup').off('vclick');
		$('#cb_back_detail').off('vclick');
		$('#cb_trial').off('vclick');
		$('#cb_trial_end').off('vclick');
		$('#cb_menu').off('vclick');
		
		/*
		$('#cb_undo').addClass('disabled');
		$('#cb_reset').addClass('disabled');
		$('#cb_giveup').addClass('disabled');
		$('#cb_back_detail').addClass('disabled');
		$('#cb_trial').addClass('disabled');
		$('#cb_trial_end').addClass('disabled');
		$('#cb_menu').addClass('disabled');
		*/
	}
}


//------------------------------------------------------------------------------
// カーソルの生成
//------------------------------------------------------------------------------
function createCursor() {
	$('#board').append('<div id="cursor"><div id="cursor0"></div><div id="cursor1" style="display: none;"></div></div>');
	
	g_jo_cursor = $('#cursor');
	//g_ls.userSetting.opt_control = 1;
}

//------------------------------------------------------------------------------
// カーソルの設定
//------------------------------------------------------------------------------
function setCursor() {
	if (g_ls.userSetting.opt_control == 1) {
		var no = (g_cursorY + g_ofsY) * 20 + (g_cursorX + g_ofsX);
		var jo = $('#cell-' + ('00' + no).substr(-3));
		
		var x = jo.position().left;
		var y = jo.position().top;
		
		g_jo_cursor.css({"left": x + 'px', "top": y +  'px'});
		g_jo_cursor.css('display', 'block');
	} else {
		g_cursorX = parseInt(g_maxXY/2, 10);
		g_cursorY = parseInt(g_maxXY/2, 10);

		g_jo_cursor.css('display', 'none');
	}
}

//------------------------------------------------------------------------------
// カーソルの移動
//------------------------------------------------------------------------------
function moveCursor() {
	var no = (g_cursorY + g_ofsY) * 20 + (g_cursorX + g_ofsX);
	var jo = $('#cell-' + ('00' + no).substr(-3));
	
	var x = jo.position().left;
	var y = jo.position().top;
	
	g_jo_cursor.stop();
	g_jo_cursor.animate({"left": x + 'px', "top": y +  'px'}, 0);
}

//------------------------------------------------------------------------------
// カーソルの有効化
//------------------------------------------------------------------------------
function enableCursor(fg) {
	var $elm = $('#board');
	if (fg) {
		$elm.off('vmousedown.board vmousemove.board vmouseup.board touchmove');
		
		$elm.on('vmousedown.board', function(e) {
			g_jo_cursor.children('#cursor1').hide();
			if (g_ls.userSetting.opt_control != 1) return;
	
			trace('board vmousedown');
			
			e.preventDefault();
	
			var startX = e.pageX;
			var startY = e.pageY;
			var ox = startX;
			var oy = startY;
			var move = 24;
			var startTime = (+new Date()); // 現在ミリ秒の取得
			
			if (g_maxXY == 19) {
				move = 16;
			}

			move = parseInt(move / ($('#main_body').width() / $(window).width()), 10);
	
			$elm.on('vmousemove.board', function(e) {
				trace('board vmousemove');
				
				var x = e.pageX - ox;
				var y = e.pageY - oy;
				
				trace("x:" + x + ", y:" + y);
	
				// かなり動いたら移動
				if (x <= -move || x >= move) {
					var dx = parseInt(x / move, 10);
					
					trace("---------- x:" + x + ", dx:" + dx);
					
					g_cursorX += dx;
					if (g_cursorX < 0) {
						g_cursorX = 0;
					} else if (g_cursorX >= g_maxXY) {
						g_cursorX = g_maxXY - 1;
					}
					
					// ox = e.pageX + (x - dx * move);
					ox = e.pageX;
				}
				if (y <= -move || y >= move) {
					var dy = parseInt(y / move, 10);
					g_cursorY += dy;
					if (g_cursorY < 0) {
						g_cursorY = 0;
					} else if (g_cursorY >= g_maxXY) {
						g_cursorY = g_maxXY - 1;
					}
					
					// oy = e.pageY + (y - dy * move);
					oy = e.pageY;
				}
				
				if (x <= -move || x >= move || y <= -move || y >= move) {
					moveCursor();
				}
				
				e.preventDefault();
			});
			$elm.on('vmouseup.board', function(e) {
				trace('board vmouseup');

				$elm.off('vmousemove.board vmouseup.board');
				
				var stay = 10;
				var x = e.pageX - startX;
				var y = e.pageY - startY;
	
				// 余り動いていないのに離したらタップ
				if (Math.abs(x) < stay && Math.abs(y) < stay && (+new Date()) - startTime < 500) {
					
					var no	= (g_cursorY + g_ofsY) * 20 + (g_cursorX + g_ofsX);
					var pos	= ('00' + no).substr(-3);
	
					// 既に石があったら置かない
					if (existStone(pos)) return false;
	
					// 禁じ手なら置けない
					if (chechStoneTaboo(pos, g_color[g_target])) return false;

					g_jo_cursor.children('#cursor1').show();
					var cursorTimer = setTimeout(
						function(){
							if (g_jo_cursor.children('#cursor1').css('display') != 'none') {
								g_jo_cursor.children('#cursor1').hide();
							}
						},
						800
					);
	
					enableGameControl(false);
					
					// ターンを実行
					execTurn(pos, g_turn, g_target);
				}
			});
			$elm.on('touchmove', function(e) {
				e.preventDefault();
			});
		});
	} else {
		$elm.off('vmousedown.board vmousemove.board vmouseup.board touchmove');
	}
}

