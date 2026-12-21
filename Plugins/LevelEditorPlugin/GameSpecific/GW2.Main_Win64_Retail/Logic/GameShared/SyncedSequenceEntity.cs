using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SyncedSequenceEntityData")]
	public class SyncedSequenceEntity : SequenceEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SyncedSequence";
		public override dynamic Realm => Data.Realm;

		public SyncedSequenceEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

