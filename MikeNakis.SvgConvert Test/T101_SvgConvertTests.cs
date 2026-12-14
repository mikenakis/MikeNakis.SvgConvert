namespace MikeNakis.SvgConvert_Test;

using MikeNakis.SvgConvert;
using static MikeNakis.Kit.GlobalStatics;
using Sys = System;
using SysCrypto = System.Security.Cryptography;
using SysIo = System.IO;
using VSTesting = Microsoft.VisualStudio.TestTools.UnitTesting;

[VSTesting.TestClass]
public sealed class T101_SvgConvertTests
{
	const string svgFileName = "MikeNakis.SvgConvert-icon.svg";

	[VSTesting.TestMethod]
	public void T101_Converts_Svg_To_Png()
	{
		string outputFilePath = SysIo.Path.Combine( outputDirectoryPath(), "MikeNakis.SvgConvert-icon.png" );
		convert( "png", inputFilePath(), outputFilePath, "--width=100" );
		report( outputFilePath );
	}

	[VSTesting.TestMethod]
	public void T102_Converts_Svg_To_Windows_Ico()
	{
		string outputFilePath = SysIo.Path.Combine( outputDirectoryPath(), "MikeNakis.SvgConvert-icon.ico" );
		convert( "windows-ico", inputFilePath(), outputFilePath );
		report( outputFilePath );
	}

	static string inputFilePath()
	{
		return SysIo.Path.Combine( Sys.AppContext.BaseDirectory, svgFileName );
	}

	// [Claude] The output directory has a fixed name, so that the tests stay deterministic.
	// [Claude] The directory is not deleted afterwards, so that the generated files can be inspected.
	static string outputDirectoryPath()
	{
		string directoryPath = SysIo.Path.Combine( SysIo.Path.GetTempPath(), "MikeNakis.SvgConvert Test" );
		SysIo.Directory.CreateDirectory( directoryPath );
		return directoryPath;
	}

	static void convert( string verb, string inputFilePath, string outputFilePath, params string[] options )
	{
		SysIo.File.Delete( outputFilePath );
		string[] arguments = [verb, .. options, inputFilePath, outputFilePath];
		int exitCode = Svg2IcoMain.Main( arguments );
		Assert( exitCode == 0 );
		Assert( SysIo.File.Exists( outputFilePath ) );
	}

	static void report( string filePath )
	{
		byte[] content = SysIo.File.ReadAllBytes( filePath );
		byte[] hash = SysCrypto.SHA256.HashData( content );
		string hashText = Sys.Convert.ToHexString( hash );
		Sys.Console.WriteLine( $"File: {filePath}" );
		Sys.Console.WriteLine( $"SHA-256: {hashText}" );
	}
}
