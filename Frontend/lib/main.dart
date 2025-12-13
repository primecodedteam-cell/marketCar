import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:flutter_localizations/flutter_localizations.dart';
import 'package:flutter_screenutil/flutter_screenutil.dart';

// استيراد الملفات الخاصة بك
import 'core/theme/light_theme.dart';
import 'core/theme/dark_theme.dart';
import 'features/settings/presentation/cubit/settings_cubit.dart';
import 'features/settings/presentation/cubit/settings_state.dart';

// ملف الترجمة
import 'l10n/generated/app_localizations.dart';

void main() {
  runApp(const CarsMarketApp());
}

class CarsMarketApp extends StatelessWidget {
  const CarsMarketApp({super.key});

  @override
  Widget build(BuildContext context) {
    return ScreenUtilInit(
      designSize: const Size(375, 812),
      minTextAdapt: true,
      splitScreenMode: true,
      builder: (context, child) {
        return BlocProvider(
          create: (context) => SettingsCubit(),
          child: BlocBuilder<SettingsCubit, SettingsState>(
            builder: (context, state) {
              return MaterialApp(
                debugShowCheckedModeBanner: false,

                // 1. عنوان التطبيق (يدعم الترجمة بفضل onGenerateTitle)
                onGenerateTitle: (context) {
                  return AppLocalizations.of(context)?.appName ?? 'Cars Market';
                },

                // 2. الثيم
                theme: lightTheme(),
                darkTheme: darkTheme(),
                // الآن state.themeMode موجودة ومعرفة في ملف الـ state الجديد
                themeMode: state.themeMode,

                // 3. اللغة
                // الآن state.locale موجودة ومعرفة في ملف الـ state الجديد
                locale: state.locale,

                localizationsDelegates: const [
                  AppLocalizations.delegate,
                  GlobalMaterialLocalizations.delegate,
                  GlobalWidgetsLocalizations.delegate,
                  GlobalCupertinoLocalizations.delegate,
                ],
                supportedLocales: AppLocalizations.supportedLocales,

                // 4. الصفحة الرئيسية (مفصولة لحل مشكلة Context)
                home: const TestHomePage(),
              );
            },
          ),
        );
      },
    );
  }
}

// ==========================================
// الصفحة الرئيسية (منفصلة)
// ==========================================
class TestHomePage extends StatelessWidget {
  const TestHomePage({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: Text(AppLocalizations.of(context)?.appName ?? "Home"),
        actions: [
          // زر لتجربة تغيير اللغة (اختياري)
          IconButton(
            icon: const Icon(Icons.language),
            onPressed: () {
              final isArabic =
                  Localizations.localeOf(context).languageCode == 'ar';
              context.read<SettingsCubit>().changeLanguage(
                isArabic ? 'en' : 'ar',
              );
            },
          ),
          // زر لتجربة تغيير الثيم (اختياري)
          IconButton(
            icon: const Icon(Icons.brightness_6),
            onPressed: () {
              final isDark = Theme.of(context).brightness == Brightness.dark;
              context.read<SettingsCubit>().changeTheme(
                isDark ? ThemeMode.light : ThemeMode.dark,
              );
            },
          ),
        ],
      ),
      body: Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Text(
              AppLocalizations.of(context)?.login ?? "Login Text Missing",
              style: Theme.of(context).textTheme.headlineMedium,
            ),
            const SizedBox(height: 20),
            const Text(
              "إذا رأيت هذا النص، فالتطبيق يعمل بنجاح! 🎉",
              style: TextStyle(fontSize: 16),
            ),
          ],
        ),
      ),
    );
  }
}
