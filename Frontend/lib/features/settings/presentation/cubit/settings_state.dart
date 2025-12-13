import 'package:flutter/material.dart';

class SettingsState {
  final ThemeMode themeMode;
  final Locale locale;

  // القيم الافتراضية نضعها هنا
  const SettingsState({
    this.themeMode = ThemeMode.system, 
    this.locale = const Locale('en'),
  });

  // دالة مساعدة لتحديث قيمة واحدة فقط والإبقاء على الأخرى كما هي
  SettingsState copyWith({ThemeMode? themeMode, Locale? locale}) {
    return SettingsState(
      themeMode: themeMode ?? this.themeMode,
      locale: locale ?? this.locale,
    );
  }
}