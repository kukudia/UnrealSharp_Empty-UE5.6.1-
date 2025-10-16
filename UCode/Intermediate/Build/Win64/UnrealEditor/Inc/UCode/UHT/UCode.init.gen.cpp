// Copyright Epic Games, Inc. All Rights Reserved.
/*===========================================================================
	Generated code exported from UnrealHeaderTool.
	DO NOT modify this manually! Edit the corresponding .h files instead!
===========================================================================*/

#include "UObject/GeneratedCppIncludes.h"
PRAGMA_DISABLE_DEPRECATION_WARNINGS
void EmptyLinkFunctionForGeneratedCodeUCode_init() {}
	UCODE_API UFunction* Z_Construct_UDelegateFunction_UCode_OnEnemyDied__DelegateSignature();
	static FPackageRegistrationInfo Z_Registration_Info_UPackage__Script_UCode;
	FORCENOINLINE UPackage* Z_Construct_UPackage__Script_UCode()
	{
		if (!Z_Registration_Info_UPackage__Script_UCode.OuterSingleton)
		{
			static UObject* (*const SingletonFuncArray[])() = {
				(UObject* (*)())Z_Construct_UDelegateFunction_UCode_OnEnemyDied__DelegateSignature,
			};
			static const UECodeGen_Private::FPackageParams PackageParams = {
				"/Script/UCode",
				SingletonFuncArray,
				UE_ARRAY_COUNT(SingletonFuncArray),
				PKG_CompiledIn | 0x00000000,
				0x2F1412C7,
				0xD593D744,
				METADATA_PARAMS(0, nullptr)
			};
			UECodeGen_Private::ConstructUPackage(Z_Registration_Info_UPackage__Script_UCode.OuterSingleton, PackageParams);
		}
		return Z_Registration_Info_UPackage__Script_UCode.OuterSingleton;
	}
	static FRegisterCompiledInInfo Z_CompiledInDeferPackage_UPackage__Script_UCode(Z_Construct_UPackage__Script_UCode, TEXT("/Script/UCode"), Z_Registration_Info_UPackage__Script_UCode, CONSTRUCT_RELOAD_VERSION_INFO(FPackageReloadVersionInfo, 0x2F1412C7, 0xD593D744));
PRAGMA_ENABLE_DEPRECATION_WARNINGS
