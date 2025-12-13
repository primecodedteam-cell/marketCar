import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'settings_state.dart';

class SettingsCubit extends Cubit<SettingsState> {
  // نبدأ بالحالة الافتراضية
  SettingsCubit() : super(const SettingsState());

  // دالة تغيير الثيم
  void changeTheme(ThemeMode mode) {
    // نحدث الثيم فقط ونحتفظ باللغة الحالية كما هي
    emit(state.copyWith(themeMode: mode));
  }

  // دالة تغيير اللغة
  void changeLanguage(String langCode) {
    // نحدث اللغة فقط ونحتفظ بالثيم الحالي كما هو
    emit(state.copyWith(locale: Locale(langCode)));
  }
}