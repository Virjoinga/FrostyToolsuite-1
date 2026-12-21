using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "NuiSpeechTriggerEntityData")]
	public class NuiSpeechTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "NuiSpeechTrigger";
		public override dynamic Realm => Data.Realm;

		public NuiSpeechTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

