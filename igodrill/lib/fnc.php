<?php

// --------------------------------------------------------------------------------
// 改行を揃える
// --------------------------------------------------------------------------------
function cnvCRLF($str) {
	return preg_replace('/(\r\n|\r|\n)/', "\r\n", $str);
}

// --------------------------------------------------------
// 簡易セッション管理
// --------------------------------------------------------
function sessionKey($key) {
	return SESSION_PREFIX. $key;
}
function setSession($key, $value) {
	$key = sessionKey($key);
	$_SESSION[$key] = $value;
}
function getSession($key, $default = null) {
	$key = sessionKey($key);
	return isset($_SESSION[$key]) ? $_SESSION[$key] : $default;
}
function deleteSession($key) {
	$key = sessionKey($key);
	unset($_SESSION[$key]);
}


// --------------------------------------------------------
// 入れ子 JSON 配列データのログをとる
// --------------------------------------------------------
function logArrayData($ary_log, $data) {
	foreach($data as $k => $v) {
		if (is_array($v)) {
			$ary_log = logArrayData($ary_log, $v);
		} else {
			$ary_log[] = sprintf('"%s":"%s"', $k, $v);
		}
	}
	
	return $ary_log;
}


// --------------------------------------------------------
// ログ文字列の配列を処理する
// --------------------------------------------------------
function _parseLogStr($add_str, $tab = 0) {
	$log_str = '';
	if (is_array($add_str)) {
		foreach($add_str as $k => $v) {
			if (is_array($v)) {
				$log_str .= str_repeat("\t", $tab) . $k . ' => ';
				$log_str .= "\n";
				$log_str .= _parseLogStr($v, $tab+1);
			} else {
				$log_str .= str_repeat("\t", $tab) . $k . ' => ' . $v;
				$log_str .= "\n";
			}
		}
	} else if ($add_str != '') {
		$log_str .= str_repeat("\t", $tab) . $add_str;
		$log_str .= "\n";
	}
	
	return $log_str;
}

// --------------------------------------------------------
// $_SERVER か 生ヘッダからヘッダを取得する
// --------------------------------------------------------
function getServerOrHeaders($key) {
	$res = null;
	if (isset($_SERVER[$key])) {
		$res = $_SERVER[$key];
	} else {
		$headers = getallheaders();
		if (isset($headers[$key])) {
			$res = $headers[$key];
		}
	}
	return $res;
}

// --------------------------------------------------------
// ログ
// --------------------------------------------------------
function debugLog($fname, $add_str = '') {
	
	if (!DEBUG) return;
	
	if (strpos($fname, 'a1') || 
		strpos($fname, 'b1') || 
		strpos($fname, 'c1') || 
		strpos($fname, 'c2') || 
		strpos($fname, 'd1') || 
		strpos($fname, 'd2') || 
		strpos($fname, 'au') || 
		strpos($fname, 'index') || 
		strpos($fname, 'game') || 
		strpos($fname, 'serial') || 
		strpos($fname, 'campaign') || 
		strpos($fname, 'help') ) {
		return;
	}
	
	$fp = fopen($fname, "a+b");

	if($fp) {
		$log_str = date("Y/m/d H:i:s");
		$log_str .= "\n";
		$log_str .= $_SERVER['REMOTE_ADDR'];
		$log_str .= "\n";
		$log_str .= $_SERVER['HTTP_USER_AGENT'];
		$log_str .= "\n";
		
		/*
		if (is_array($add_str)) {
			foreach($add_str as $k => $v) {
				$log_str .= $k . ' => ' . $v;
				$log_str .= "\n";
			}
		} else if ($add_str != '') {
			$log_str .= $add_str;
			$log_str .= "\n";
		}
		*/
		$log_str .= _parseLogStr($add_str);
		
		$log_str .= "\t";
		$log_str .= 'HTTP_HEADERS = array(';
		$log_str .= "\n";
		foreach (getallheaders() as $k => $v) {
			$log_str .= "\t\t";
			$log_str .= '[' . $k . '] => ' . $v;
			$log_str .= "\n";
		}
		$log_str .= "\t";
		$log_str .= ')';
		$log_str .= "\n";

		$log_str .= "\t";
		$log_str .= '$_SERVER = array(';
		$log_str .= "\n";
		foreach ($_SERVER as $k => $v) {
			$log_str .= "\t\t";
			$log_str .= '[' . $k . '] => ' . $v;
			$log_str .= "\n";
		}
		$log_str .= "\t";
		$log_str .= ')';
		$log_str .= "\n";
		
		if (count($_GET) > 0) {
			$log_str .= "\t";
			$log_str .= '$_GET = array(';
			$log_str .= "\n";
			foreach ($_GET as $k => $v) {
				$log_str .= "\t\t";
				$log_str .= '[' . $k . '] => ' . $v;
				$log_str .= "\n";
			}
			$log_str .= "\t";
			$log_str .= ')';
			$log_str .= "\n";
		}

		if (count($_POST) > 0) {
			$log_str .= "\t";
			$log_str .= '$_POST = array(';
			$log_str .= "\n";
			foreach ($_POST as $k => $v) {
				$log_str .= "\t\t";
				$log_str .= '[' . $k . '] => ' . $v;
				$log_str .= "\n";
			}
			$log_str .= "\t";
			$log_str .= ')';
			$log_str .= "\n";
		}

		if (count($_COOKIE) > 0) {
			$log_str .= "\t";
			$log_str .= '$_COOKIE = array(';
			$log_str .= "\n";
			foreach ($_COOKIE as $k => $v) {
				$log_str .= "\t\t";
				$log_str .= '[' . $k . '] => ' . $v;
				$log_str .= "\n";
			}
			$log_str .= "\t";
			$log_str .= ')';
			$log_str .= "\n";
		}

		fwrite($fp, $log_str, strlen($log_str));
		fclose($fp);
	}
}

?>