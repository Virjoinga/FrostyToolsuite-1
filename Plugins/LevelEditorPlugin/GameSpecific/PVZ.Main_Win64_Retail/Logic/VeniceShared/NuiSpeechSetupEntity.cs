using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "NuiSpeechSetupEntityData")]
	public class NuiSpeechSetupEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "NuiSpeechSetup";
		public override dynamic Realm => Data.Realm;

		public NuiSpeechSetupEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

